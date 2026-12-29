// SPDX-FileCopyrightText: 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

using System.Diagnostics;
using System.Xml.Linq;

namespace MapDataProcessing.Tests
{
    internal static class MapDataProcessingRunner
    {
        internal static int Run(string testDir, TimeSpan timeout, params (string MapName, string LogFileName)[] maps)
        {
            return Run(false, testDir, timeout, maps);
        }

        internal static int RunRealMaps(string testDir, TimeSpan timeout, params (string MapName, string LogFileName)[] maps)
        {
            return Run(true, testDir, timeout, maps);
        }

        private static int Run(bool useRealData, string testDir, TimeSpan timeout, params (string MapName, string LogFileName)[] maps)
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
                string dataDir = useRealData ? Path.Combine(mapDir, "data") : Path.Combine(mapDir, "tests", "MapDataProcessing.Tests", "TestData", mapName);

                string mapTestDir = Path.Combine(testDir, mapName);
                Directory.CreateDirectory(mapTestDir);

                string kmlDir;

                if (useRealData)
                {
                    kmlDir = Path.Combine(dataDir, "kml", mapName);
                }
                else
                {
                    kmlDir = Path.Combine(mapTestDir, "kml");
                    Directory.CreateDirectory(kmlDir);

                    foreach (string file in Directory.GetFiles(Path.Combine(dataDir, "kml"), "*.kml"))
                    {
                        File.Copy(file, Path.Combine(kmlDir, Path.GetFileName(file)));
                    }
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
                    string outputDir = resolution.Attribute("outputDir")!.Value;

                    if (useRealData)
                    {
                        outputDir = Path.Combine("generated", "InfoKml", mapName, Path.GetFileName(outputDir));
                    }

                    resolution.SetAttributeValue("outputDir", Path.Combine(mapTestDir, outputDir));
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
