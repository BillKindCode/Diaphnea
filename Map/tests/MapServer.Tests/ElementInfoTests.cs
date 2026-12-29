using System.Globalization;
using System.Text.Json;

namespace MapServer.Tests
{
    [TestClass]
    public sealed class ElementInfoTests
    {
        [TestMethod]
        [DataRow("Paris", 1)]
        [DataRow("BourgEnBresse", 2)]
        [DataRow("Franconville", 3)]
        [DataRow("Aveyron", 4)]
        [DataRow("Rhin", 5)]
        [DataRow("SevreNiortaise", 6)]
        [DataRow("12", 7)]
        [DataRow("Bretagne", 8)]
        [DataRow("Corse", 9)]
        [DataRow("France", 10)]
        public async Task ElementInfoRequestReturnsExpectedInfo(string elementId, int seed)
        {
            string json = await GetResponseJson($"2 _France {elementId}", "2", seed);
            string mapDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
            string referencePath = Path.Combine(mapDir, "tests", "MapServer.Tests", "ReferenceResponses", $"ElementInfo.France.{elementId}.json");

            using JsonDocument expected = JsonDocument.Parse(File.ReadAllText(referencePath));
            using JsonDocument actual = JsonDocument.Parse(json);
            Assert.IsTrue(JsonElement.DeepEquals(expected.RootElement, actual.RootElement));

            // To create or update the reference files, temporarily disable the reference file reading and JSON comparison above,
            // and uncomment the following instructions.
            //Directory.CreateDirectory(Path.GetDirectoryName(referencePath)!);
            //File.WriteAllText(referencePath, json);
        }

        [TestMethod]
        [DataRow("_France UnknownElement", 12, "Unknown element id ('UnknownElement') in ELEMENT_INFO request", 1000)]
        [DataRow("_France", 10, "Not enough tokens in ELEMENT_INFO request (4 tokens, 5 expected)", 1001)]
        public async Task InvalidElementInfoRequestReturnsError(string parameters, int errorCode, string errorMessage, int seed)
        {
            string json = await GetResponseJson($"2 {parameters}", "10", seed);

            string expectedJson = JsonSerializer.Serialize(new
            {
                error = errorCode,
                message = errorMessage
            });

            using JsonDocument expected = JsonDocument.Parse(expectedJson);
            using JsonDocument actual = JsonDocument.Parse(json);

            Assert.IsTrue(JsonElement.DeepEquals(expected.RootElement, actual.RootElement));
        }

        private static async Task<string> GetResponseJson(string requestBody, string expectedMessageType, int seed)
        {
            Random random = new Random(seed);

            string socketId = random.Next(1, int.MaxValue).ToString(CultureInfo.InvariantCulture);
            string requestId = random.Next(1, int.MaxValue).ToString(CultureInfo.InvariantCulture);
            string request = $"{socketId} {requestId} {requestBody}";

            string response = await MapServerRunner.Run(request, TimeSpan.FromSeconds(10));

            string[] parts = response.Split(' ', 4);

            Assert.AreEqual(4, parts.Length);
            Assert.AreEqual(socketId, parts[0]);
            Assert.AreEqual(requestId, parts[1]);
            Assert.AreEqual(expectedMessageType, parts[2]);

            return parts[3];
        }
    }
}
