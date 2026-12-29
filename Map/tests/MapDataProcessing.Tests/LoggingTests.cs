// SPDX-FileCopyrightText: 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

using System.Diagnostics;
using System.Xml.Linq;

namespace MapDataProcessing.Tests
{
    [TestClass]
    public sealed class LoggingTests
    {
        [TestMethod]
        public void CustomLogFileIsClearedBeforeProcessing()
        {
            string testDir = Directory.CreateTempSubdirectory("MapDataProcessing-").FullName;

            try
            {
                string logPath = Path.Combine(testDir, "custom_log.txt");
                File.WriteAllText(logPath, "Previous execution\n");

                Assert.AreEqual(0, MapDataProcessingRunner.Run(testDir, TimeSpan.FromSeconds(20), ("Map1", "custom_log.txt")));

                string log = File.ReadAllText(logPath);

                StringAssert.Contains(log, "Creating elements...");
                Assert.DoesNotContain("Previous execution", log, StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(testDir, true);
            }
        }

        [TestMethod]
        public void ConfigurationLoadingMessageIsWrittenToCustomLogFile()
        {
            string testDir = Directory.CreateTempSubdirectory("MapDataProcessing-").FullName;

            try
            {
                Assert.AreEqual(0, MapDataProcessingRunner.Run(testDir, TimeSpan.FromSeconds(20), ("Map1", "custom_log.txt")));

                string logPath = Path.Combine(testDir, "custom_log.txt");
                string log = File.ReadAllText(logPath);

                StringAssert.Contains(log, "Loading configurationfile");
            }
            finally
            {
                Directory.Delete(testDir, true);
            }
        }

        [TestMethod]
        public void DefaultLogFileIsNotCreatedWhenUsingCustomLogFile()
        {
            string testDir = Directory.CreateTempSubdirectory("MapDataProcessing-").FullName;

            try
            {
                Assert.AreEqual(0, MapDataProcessingRunner.Run(testDir, TimeSpan.FromSeconds(20), ("Map1", "custom_log.txt")));

                Assert.IsFalse(File.Exists(Path.Combine(testDir, "log.txt")));
            }
            finally
            {
                Directory.Delete(testDir, true);
            }
        }

        [TestMethod]
        public void SharedLogFileContainsMessagesFromBothMaps()
        {
            string testDir = Directory.CreateTempSubdirectory("MapDataProcessing-").FullName;

            try
            {
                Assert.AreEqual(0, MapDataProcessingRunner.Run(testDir, TimeSpan.FromSeconds(20), ("Map1", "custom_log.txt"), ("Map2", "custom_log.txt")));

                string logPath = Path.Combine(testDir, "custom_log.txt");
                string[] lines = File.ReadAllLines(logPath);

                Assert.AreEqual(2, lines.Count(line => line == "Message: Creating elements..."));
            }
            finally
            {
                Directory.Delete(testDir, true);
            }
        }

        [TestMethod]
        public void DistinctLogFilesAreBothClearedBeforeProcessing()
        {
            string testDir = Directory.CreateTempSubdirectory("MapDataProcessing-").FullName;

            try
            {
                string logPath1 = Path.Combine(testDir, "log1.txt");
                string logPath2 = Path.Combine(testDir, "log2.txt");

                File.WriteAllText(logPath1, "Previous execution\n");
                File.WriteAllText(logPath2, "Previous execution\n");

                Assert.AreEqual(0, MapDataProcessingRunner.Run(testDir, TimeSpan.FromSeconds(20), ("Map1", "log1.txt"), ("Map2", "log2.txt")));

                string log1 = File.ReadAllText(logPath1);
                string log2 = File.ReadAllText(logPath2);

                StringAssert.Contains(log1, "Creating elements...");
                StringAssert.Contains(log2, "Creating elements...");

                Assert.DoesNotContain("Previous execution", log1, StringComparison.Ordinal);
                Assert.DoesNotContain("Previous execution", log2, StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(testDir, true);
            }
        }

        [TestMethod]
        public void ConfigurationLoadingMessagesAreWrittenToTheirRespectiveLogFiles()
        {
            string testDir = Directory.CreateTempSubdirectory("MapDataProcessing-").FullName;

            try
            {
                Assert.AreEqual(0, MapDataProcessingRunner.Run(testDir, TimeSpan.FromSeconds(20), ("Map1", "log1.txt"), ("Map2", "log2.txt")));

                string log1 = File.ReadAllText(Path.Combine(testDir, "log1.txt"));
                string log2 = File.ReadAllText(Path.Combine(testDir, "log2.txt"));

                StringAssert.Contains(log1, "MapData_Map1.xml");
                StringAssert.Contains(log2, "MapData_Map2.xml");

                Assert.DoesNotContain("MapData_Map2.xml", log1, StringComparison.Ordinal);
                Assert.DoesNotContain("MapData_Map1.xml", log2, StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(testDir, true);
            }
        }
    }
}
