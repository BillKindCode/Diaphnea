// SPDX-FileCopyrightText: 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

using System.Text.Json;

namespace MapServer.Tests
{
    [TestClass]
    public sealed class ItemDataTests
    {
        [TestMethod]
        [DataRow(50, 0, 201)] // Indre department (polygon)
        [DataRow(50, 1, 202)]
        [DataRow(50, 2, 203)]
        [DataRow(50, 3, 204)]
        [DataRow(50, 4, 205)]
        [DataRow(130, 0, 206)] // city of Antibes (point)
        [DataRow(130, 1, 207)]
        [DataRow(130, 2, 208)]
        [DataRow(130, 3, 209)]
        [DataRow(130, 4, 210)]
        [DataRow(640, 0, 211)] // border between the Alpes-Maritimes and Var departments (line)
        [DataRow(640, 1, 212)]
        [DataRow(640, 2, 213)]
        [DataRow(640, 3, 214)]
        [DataRow(640, 4, 215)]
        public async Task ItemDataRequestReturnsExpectedData(int itemId, int resolutionIndex, int seed)
        {
            string json = await MapServerRunner.GetResponseJson($"4 _France {itemId} {resolutionIndex}", "4", seed);
            string mapDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
            string referencePath = Path.Combine(mapDir, "tests", "MapServer.Tests", "ReferenceResponses", $"ItemData.France.{itemId}.{resolutionIndex}.json");

            using JsonDocument expected = JsonDocument.Parse(File.ReadAllText(referencePath));
            using JsonDocument actual = JsonDocument.Parse(json);

            Assert.IsTrue(JsonElement.DeepEquals(expected.RootElement, actual.RootElement));

            // To create or update the reference files, temporarily disable the reference file reading and JSON comparison above,
            // and uncomment the following instructions.
            //Directory.CreateDirectory(Path.GetDirectoryName(referencePath)!);
            //File.WriteAllText(referencePath, json);
        }

        [TestMethod]
        [DataRow(130, 301)]
        public async Task PointDataIsIndependentOfResolution(int itemId, int seed)
        {
            string reference = await MapServerRunner.GetResponseJson($"4 _France {itemId} 0", "4", seed);

            for (int i = 1; i < 5; ++i)
            {
                string json = await MapServerRunner.GetResponseJson($"4 _France {itemId} {i}", "4", seed + i);
                Assert.AreEqual(reference, json, $"Point data differs at resolution {i}");
            }
        }

        [TestMethod]
        [DataRow(50, 401)]
        [DataRow(640, 411)]
        public async Task PointCountIncreasesAsSampleLengthDecreases(int itemId, int seed)
        {
            int previousPointCount = 0;

            for (int i = 4; i >= 0; --i)
            {
                string json = await MapServerRunner.GetResponseJson($"4 _France {itemId} {i}", "4", seed + i);
                using JsonDocument document = JsonDocument.Parse(json);
                int pointCount = document.RootElement.GetProperty("points").GetArrayLength();

                Assert.IsTrue(pointCount > previousPointCount, $"Item {itemId}, resolution {i}: " + $"{pointCount} points, previous resolution: {previousPointCount} points");

                previousPointCount = pointCount;
            }
        }

        [TestMethod]
        [DataRow(50, -1, 0, 501)]
        [DataRow(50, 5, 4, 503)]
        [DataRow(50, int.MinValue, 0, 505)]
        [DataRow(50, int.MaxValue, 4, 507)]
        public async Task OutOfRangeResolutionIsClamped(int itemId, int resolutionIndex, int expectedResolutionIndex, int seed)
        {
            string expected = await MapServerRunner.GetResponseJson($"4 _France {itemId} {expectedResolutionIndex}", "4", seed);
            string actual = await MapServerRunner.GetResponseJson($"4 _France {itemId} {resolutionIndex}", "4", seed + 1);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow("_France -1 0", 12, "Unknown item id ('-1') in ITEM_DATA request", 601)]
        [DataRow("_France 2147483647 0", 12, "Unknown item id ('2147483647') in ITEM_DATA request", 603)]
        [DataRow("_France abc 0", 11, "Incorrect 'itemId' parameter ('abc') in ITEM_DATA request (int expected)", 604)]
        [DataRow("_France 50 abc", 11, "Incorrect 'resolutionIndex' parameter ('abc') in ITEM_DATA request (int expected)", 605)]
        [DataRow("_France 2147483648 0", 11, "Incorrect 'itemId' parameter ('2147483648') in ITEM_DATA request (int expected)", 606)]
        [DataRow("_France 50 2147483648", 11, "Incorrect 'resolutionIndex' parameter ('2147483648') in ITEM_DATA request (int expected)", 607)]
        [DataRow("_France 50", 10, "Not enough tokens in ITEM_DATA request (5 tokens, 6 expected)", 608)]
        [DataRow("_France", 10, "Not enough tokens in ITEM_DATA request (4 tokens, 6 expected)", 609)]
        public async Task InvalidItemDataRequestReturnsError(string parameters, int errorCode, string errorMessage, int seed)
        {
            string json = await MapServerRunner.GetResponseJson($"4 {parameters}", "10", seed);

            string expectedJson = JsonSerializer.Serialize(new
            {
                error = errorCode,
                message = errorMessage
            });

            using JsonDocument expected = JsonDocument.Parse(expectedJson);
            using JsonDocument actual = JsonDocument.Parse(json);

            Assert.IsTrue(JsonElement.DeepEquals(expected.RootElement, actual.RootElement));
        }
    }
}
