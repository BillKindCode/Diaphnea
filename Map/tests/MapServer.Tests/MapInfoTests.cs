// SPDX-FileCopyrightText: 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

using System.Text.Json;

namespace MapServer.Tests
{
    [TestClass]
    public sealed class MapInfoTests
    {
        [TestMethod]
        public async Task MapInfoRequestReturnsFranceMapInfo()
        {
            string response = await MapServerRunner.Run("123 456 1 _France", TimeSpan.FromSeconds(10));

            string[] parts = response.Split(' ', 4);

            Assert.AreEqual(4, parts.Length);
            Assert.AreEqual("123", parts[0]);
            Assert.AreEqual("456", parts[1]);
            Assert.AreEqual("1", parts[2]);

            string mapDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));

            string referencePath = Path.Combine(mapDir, "tests", "MapServer.Tests", "ReferenceResponses", "MapInfo.France.json");

            using JsonDocument expected = JsonDocument.Parse(File.ReadAllText(referencePath));
            using JsonDocument actual = JsonDocument.Parse(parts[3]);

            Assert.IsTrue(JsonElement.DeepEquals(expected.RootElement, actual.RootElement));
        }
    }
}
