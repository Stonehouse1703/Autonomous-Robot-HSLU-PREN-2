using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using PREN_Roboter.Graph;

namespace Detection_Yolo
{
    public class Yolo
    {
        private float? currentDistance;
        private readonly HttpClient client = new HttpClient();

        public async Task<object> AnalyzeSituation(bool isNodeDetection)
        {
            try
            {
                var jsonOutput = await CallYoloServer(isNodeDetection);
                return AnalyzeJsonResponse(jsonOutput, isNodeDetection);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler bei der Bildaufnahme: {ex.Message}");
                currentDistance = null;
                return EnumLine.Unknown;
            }
        }

        private async Task<string> CallYoloServer(bool isNodeDetection)
        {
            try
            {
                string serverUrl = $"http://localhost:5000/detect/{(isNodeDetection ? 2 : 1)}";
                var response = await client.GetAsync(serverUrl);
                string responseText = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                return responseText;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during Communication with YOLO Server: {ex.Message}");
                return "Error";
            }
        }

        private object AnalyzeJsonResponse(string jsonOutput, bool isNodeDetection)
        {
            try
            {
                var json = JObject.Parse(jsonOutput);
                var data = json["data"];
                if (data == null)
                {
                    Console.WriteLine("Keine gültigen Daten im JSON erhalten.");
                    currentDistance = null;
                    return EnumLine.Unknown;
                }

                var objects = data["objects"];
                if (objects == null || !objects.HasValues)
                {
                    Console.WriteLine("YOLO hat keine Objekte erkannt.");
                    currentDistance = null;
                    return EnumLine.Unknown;
                }

                var detectedObjects = objects
                    .Select(obj => new
                    {
                        Label = obj["label"]?.ToString(),
                        X1 = float.TryParse(obj["x1"]?.ToString(), out var x1) ? x1 : 0,
                        Y1 = float.TryParse(obj["y1"]?.ToString(), out var y1) ? y1 : 0,
                        X2 = float.TryParse(obj["x2"]?.ToString(), out var x2) ? x2 : 0,
                        Y2 = float.TryParse(obj["y2"]?.ToString(), out var y2) ? y2 : 0,
                        Confidence = float.TryParse(obj["confidence"]?.ToString(), out var confidence) ? confidence : 0,
                        Distance = int.TryParse(obj["distance"]?.ToString(), out var distance) ? distance : (int?)null
                    })
                    .ToList();

                Console.WriteLine($"Detected Objects: {String.Join(", ", detectedObjects.Select(o => o.Label))}");

                if (isNodeDetection)
                {
                    if (!detectedObjects.Any())
                        return EnumLine.Unknown;

                    var priorityLabels = new[] { "A", "B", "C", "DOT" };

                    var prioritizedNode = priorityLabels
                        .Select(label => detectedObjects.FirstOrDefault(obj => obj.Label == label))
                        .FirstOrDefault(obj => obj != null);

                    if (prioritizedNode == null)
                        return EnumLine.Unknown;

                    return prioritizedNode.Label switch
                    {
                        "A" => EnumEndPoint.A,
                        "B" => EnumEndPoint.B,
                        "C" => EnumEndPoint.C,
                        "DOT" => EnumEndPoint.DOT,
                        _ => EnumLine.Unknown
                    };
                }

                int imageHeight = 1080;  // Beispielwert, passe ggf. an
                int imagewidth = 1920;
                float thresholdY = imageHeight * 0.75f;  // unteres Viertel beginnt hier
                float middleXimage = imagewidth / 2f;
                
                var lines = detectedObjects
                    .Where(o => o.Label == "Line")
                    .Where(o => o.Y2 >= thresholdY)
                    .ToList();
                
                if (!lines.Any())
                {
                    Console.WriteLine("Keine Linien erkannt.");
                    currentDistance = null;
                    return EnumLine.Unknown;
                }

                var bottomLine = lines
                    .OrderBy(line => Math.Abs(((line.X1 + line.X2) / 2f) - middleXimage))
                    .FirstOrDefault();
                
                float middleX = (bottomLine.X1 + bottomLine.X2) / 2;
                float tolerance = 800 * 0.9f;

                var filteredObjects = detectedObjects
                    .Where(o => (o.X1 + o.X2) / 2 >= (middleX - tolerance) && (o.X1 + o.X2) / 2 <= (middleX + tolerance))
                    .OrderByDescending(o => o.Y2)
                    .ToList();

                bool foundLine = false;
                bool foundPylon = false;
                bool foundNode = false;
                bool foundBarrier = false;
                EnumLine result = EnumLine.Unknown;

                foreach (var obj in filteredObjects)
                {
                    if (obj.Label == "Node")
                    {
                        foundNode = true;
                        currentDistance = obj.Distance ?? null;
                        break;
                    }
                    else if (obj.Label == "Pylon")
                    {
                        foundPylon = true;
                        break;
                    }
                    else if (obj.Label == "RedBarrier" || obj.Label == "WhiteBarrier")
                    {
                        foundBarrier = true;
                    }
                    else if (obj.Label == "Line")
                    {
                        foundLine = true;
                    }
                }

                if (!foundNode)
                {
                    currentDistance = null;
                }

                Console.WriteLine("Gefilterte Objekte: " +
                                  $"Line: {foundLine}" +
                                  $" | Pylon: {foundPylon}" +
                                  $" | Node: {foundNode}" +
                                  $" | Barrier: {foundBarrier}");

                if (foundPylon)
                {
                    return foundBarrier ? EnumLine.BarrierAndPylon : EnumLine.Pylon;
                }
                else if (foundBarrier)
                {
                    return EnumLine.Barrier;
                }
                else if (foundLine)
                {
                    return EnumLine.EmptyLine;
                }
                else
                {
                    return EnumLine.Unknown;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler bei der JSON-Auswertung: {ex.Message}");
                currentDistance = null;
                return EnumLine.Unknown;
            }
        }

        public float? getDistance()
        {
            return currentDistance;
        }
    }
}
