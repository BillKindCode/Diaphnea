using System.Diagnostics;
using System.Xml.Linq;

namespace MapDataProcessing.Tests
{
    [TestClass]
    public sealed class LogginTests
    {
        [TestMethod]
        public void CustomLogFileIsClearedBeforeProcessing()
        {
            string testDir = Directory.CreateTempSubdirectory("MapDataProcessing-").FullName;

            try
            {
                string logPath = Path.Combine(testDir, "custom_log.txt");
                File.WriteAllText(logPath, "Previous execution\n");

                Assert.AreEqual(0, RunMapDataProcessing(testDir, TimeSpan.FromSeconds(20), ("Map1", "custom_log.txt")));

                string log = File.ReadAllText(logPath);

                StringAssert.Contains(log, "Creating elements...");
                Assert.DoesNotContain("Previous execution", log, StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(testDir, true);
            }
        }

        private static int RunMapDataProcessing(string testDir, TimeSpan timeout, params (string MapName, string LogFileName)[] maps)
        {
            string mapDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
            string sourceDir = Path.Combine(mapDir, "src", "MapDataProcessing");
            string configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
            string executablePath = Path.Combine(sourceDir, "bin", configuration, "net10.0", "MapDataProcessing.dll");

            ProcessStartInfo startInfo = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = testDir,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(executablePath);

            foreach ((string mapName, string logFileName) in maps)
            {
                string dataDir = Path.Combine(mapDir, "tests", "MapDataProcessing.Tests", "TestData", mapName);

                string mapTestDir = Path.Combine(testDir, mapName);

                string kmlDir = Path.Combine(mapTestDir, "kml");
                Directory.CreateDirectory(kmlDir);

                foreach (string file in Directory.GetFiles(Path.Combine(dataDir, "kml"), "*.kml"))
                {
                    File.Copy(file, Path.Combine(kmlDir, Path.GetFileName(file)));
                }

                string xmlFileName = $"MapData_{mapName}.xml";

                XDocument document = XDocument.Load(Path.Combine(dataDir, xmlFileName));

                XElement root = document.Root!;
                XElement parameters = root.Element("parameters")!;

                XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

                root.SetAttributeValue(xsi + "noNamespaceSchemaLocation", new Uri(Path.Combine(sourceDir, "XmlMapData.xsd")).AbsoluteUri);

                parameters.SetAttributeValue("logFileName", logFileName);
                parameters.SetAttributeValue("kmlDir", kmlDir);

                parameters.SetAttributeValue("cppGenerationDir", Path.Combine(mapTestDir, "generated", "cpp"));

                foreach (XElement resolution in root.Element("resolutionList")!.Elements("resolution"))
                {
                    resolution.SetAttributeValue("outputDir", Path.Combine(mapTestDir, resolution.Attribute("outputDir")!.Value));
                }

                string xmlPath = Path.Combine(mapTestDir, xmlFileName);
                document.Save(xmlPath);

                startInfo.ArgumentList.Add(xmlPath);
            }

            using Process process = Process.Start(startInfo) ?? throw new InvalidOperationException("Cannot start MapDataProcessing");

            if (!process.WaitForExit(timeout))
            {
                process.Kill(true);
                process.WaitForExit();
                Assert.Fail("MapDataProcessing timed out");
            }

            return process.ExitCode;
        }
    }
}
