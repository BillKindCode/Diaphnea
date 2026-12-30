// SPDX-FileCopyrightText: 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

using System.Text.Json;

namespace MapServer.Tests
{
    [TestClass]
    public sealed class ElementsInfoTests
    {
        [TestMethod]
        [DataRow("Paris", 101)]
        [DataRow("Paris Paris", 102)]
        [DataRow("Paris Aveyron 12", 103)]
        [DataRow("12 Aveyron Paris", 104)]
        [DataRow("Paris BourgEnBresse Franconville Aveyron Rhin SevreNiortaise 12 Bretagne Corse France", 105)]
        public async Task ElementsInfoRequestReturnsExpectedInfo(string elementIds, int seed)
        {
            string json = await MapServerRunner.GetResponseJson($"3 _France {elementIds}", "3", seed);

            string[] references = elementIds.Split(' ').Select(MapServerRunner.ReadElementInfoReference).ToArray();

            string expectedJson = "[" + string.Join(",", references) + "]";

            using JsonDocument expected = JsonDocument.Parse(expectedJson);
            using JsonDocument actual = JsonDocument.Parse(json);

            Assert.IsTrue(JsonElement.DeepEquals(expected.RootElement, actual.RootElement));
        }

        [TestMethod]
        [DataRow("_France", 10, "Not enough tokens in ELEMENTS_INFO request (4 tokens, 5 expected)", 1101)]
        [DataRow("_France UnknownElement Paris", 12, "Unknown element id ('UnknownElement') in ELEMENTS_INFO request", 1102)]
        [DataRow("_France Paris UnknownElement Aveyron", 12, "Unknown element id ('UnknownElement') in ELEMENTS_INFO request", 1103)]
        [DataRow("_France Paris Aveyron UnknownElement", 12, "Unknown element id ('UnknownElement') in ELEMENTS_INFO request", 1104)]
        public async Task InvalidElementsInfoRequestReturnsError(string parameters, int errorCode, string errorMessage, int seed)
        {
            string json = await MapServerRunner.GetResponseJson($"3 {parameters}", "10", seed);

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
