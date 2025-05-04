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

        public async Task<EnumLine> AnalyzeLiveImage()
        {
            try
            {
                var jsonOutput = await RequestImageAnalysis();
                return AnalyzeJsonResponse(jsonOutput);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler bei der Bildaufnahme: {ex.Message}");
                currentDistance = null;
                return EnumLine.Unknown;
            }
        }

        public async Task<EnumLine> AnalyzeTestImage(string imagePath)
        {
            try
            {
                using (var content = new MultipartFormDataContent())
                {
                    var fileContent = new ByteArrayContent(File.ReadAllBytes(imagePath));
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                    content.Add(fileContent, "image", Path.GetFileName(imagePath));

                    string url = "http://localhost:5000/detect_image";
                    var response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    string jsonOutput = await response.Content.ReadAsStringAsync();
                    return AnalyzeJsonResponse(jsonOutput);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler bei der Testbildanalyse: {ex.Message}");
                currentDistance = null;
                return EnumLine.Unknown;
            }
        }

        private async Task<string> RequestImageAnalysis()
        {
            try
            {
                string serverUrl = "http://localhost:5000/detect";
                var response = await client.GetAsync(serverUrl);
                string responseText = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                return responseText;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler beim Senden der Analyseanfrage: {ex.Message}");
                return "Error";
            }
        }

        private EnumLine AnalyzeJsonResponse(string jsonOutput)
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
                    Console.WriteLine("Keine Objekte erkannt.");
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

                var lines = detectedObjects.Where(o => o.Label == "Line").OrderBy(o => o.Y2).ToList();
                if (!lines.Any())
                {
                    Console.WriteLine("Keine Linien erkannt.");
                    currentDistance = null;
                    return EnumLine.Unknown;
                }

                var bottomLine = lines.Last();
                float middleX = (bottomLine.X1 + bottomLine.X2) / 2;
                float tolerance = 800 * 0.1f;

                var filteredObjects = detectedObjects
                    .Where(o => (o.X1 + o.X2) / 2 >= (middleX - tolerance) && (o.X1 + o.X2) / 2 <= (middleX + tolerance))
                    .OrderByDescending(o => o.Y2)
                    .ToList();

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
                        result = EnumLine.Node;
                        break;
                    }

                    if (obj.Label == "Pylon")
                    {
                        foundPylon = true;
                        result = EnumLine.Pylon;
                        break;
                    }

                    if (obj.Label == "RedBarrier" || obj.Label == "WhiteBarrier")
                    {
                        foundBarrier = true;
                        result = EnumLine.Barrier;
                    }
                    else if (obj.Label == "Line")
                    {
                        result = EnumLine.EmptyLine;
                    }
                }

                if (!foundNode)
                {
                    currentDistance = null;
                }

                if (foundPylon)
                {
                    return foundBarrier ? EnumLine.BarrierAndPylon : EnumLine.Pylon;
                }

                return result == EnumLine.Unknown ? EnumLine.Unknown : result;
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
