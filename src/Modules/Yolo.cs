using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using PREN_Roboter.Graph;

namespace Detection_Yolo
{
    public class Yolo
    {
        private readonly HttpClient client = new HttpClient();

        public async Task<DetectionResult> AnalyzeLiveImage()
        {
            try
            {
                // Bild an Server zur Aufnahme und Analyse senden
                var jsonOutput = await RequestImageAnalysis();

                try
                {
                    var json = JObject.Parse(jsonOutput);

                    // Überprüfen, ob der JSON-Inhalt das erwartete Format hat
                    var data = json["data"];
                    if (data == null)
                    {
                        Console.WriteLine("Keine gültigen Daten im JSON erhalten.");
                        return DetectionResult.Unknown;
                    }

                    var objects = data["objects"];
                    if (objects == null || !objects.HasValues)
                    {
                        Console.WriteLine("Keine Objekte erkannt.");
                        return DetectionResult.Unknown;
                    }

                    var detectedObjects = objects
                        .Select(obj => new
                        {
                            Label = obj["label"]?.ToString(),
                            X1 = float.TryParse(obj["x1"]?.ToString(), out var x1) ? x1 : 0,
                            Y1 = float.TryParse(obj["y1"]?.ToString(), out var y1) ? y1 : 0,
                            X2 = float.TryParse(obj["x2"]?.ToString(), out var x2) ? x2 : 0,
                            Y2 = float.TryParse(obj["y2"]?.ToString(), out var y2) ? y2 : 0,
                            Confidence = float.TryParse(obj["confidence"]?.ToString(), out var confidence) ? confidence : 0
                        })
                        .ToList();

                    // Finde alle Linien
                    var lines = detectedObjects.Where(o => o.Label == "Line").OrderBy(o => o.Y2).ToList();
                    if (!lines.Any())
                    {
                        Console.WriteLine("Keine Linien erkannt.");
                        return DetectionResult.Unknown;
                    }

                    // Wähle die unterste Linie
                    var bottomLine = lines.Last();
                    float middleX = (bottomLine.X1 + bottomLine.X2) / 2;

                    // Setze eine Toleranz von ±10% der Bildbreite
                    float tolerance = 800 * 0.1f;

                    // Filtere Objekte, die in der Toleranzzone liegen (±10% von der Bildmitte)
                    var filteredObjects = detectedObjects
                        .Where(o => (o.X1 + o.X2) / 2 >= (middleX - tolerance) && (o.X1 + o.X2) / 2 <= (middleX + tolerance))
                        .OrderByDescending(o => o.Y2)  // Von unten nach oben sortieren
                        .ToList();

                    bool foundPylon = false;
                    bool foundNode = false;
                    bool foundBarrier = true;
                    DetectionResult result = DetectionResult.Unknown;

                    foreach (var obj in filteredObjects)
                    {
                        // Stoppe die Analyse, wenn ein Node gefunden wird
                        if (obj.Label == "Node")
                        {
                            foundNode = true;
                            break;
                        }

                        // Wenn ein Pylon gefunden wird, füge ihn zum Ergebnis hinzu
                        if (obj.Label == "Pylon")
                        {
                            foundPylon = true;
                            result = DetectionResult.Pylon;
                            break;
                        }

                        // Überprüfe die Objekte und bestimme das Ergebnis
                        if (obj.Label == "RedBarrier" || obj.Label == "WhiteBarrier")
                        {
                            foundBarrier = true;
                            result = DetectionResult.Barrier;
                        }
                        else if (obj.Label == "Line")
                        {
                            result = DetectionResult.EmptyLine;
                        }
                    }

                    // Rückgabe basierend auf den gefundenen Objekten
                    if (foundPylon)
                    {
                        if (foundBarrier)
                        {
                            return DetectionResult.BarrierAndPylon;
                        }
                        return DetectionResult.Pylon;
                    }
                    
                    return result == DetectionResult.Unknown ? DetectionResult.Unknown : result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fehler bei der Bildanalyse: {ex.Message}");
                    return DetectionResult.Unknown;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler bei der Bildaufnahme: {ex.Message}");
                return DetectionResult.Unknown;
            }
        }

        private async Task<string> RequestImageAnalysis()
        {
            try
            {
                string serverUrl = "http://localhost:5000/detect";
                var response = await client.GetAsync(serverUrl); // GET statt POST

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
    }
}