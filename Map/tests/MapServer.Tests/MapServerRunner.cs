// SPDX-FileCopyrightText: 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace MapServer.Tests
{
    internal static class MapServerRunner
    {
        internal static async Task<string> Run(string request, TimeSpan timeout)
        {
            string mapDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
            string configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
            string executablePath = Path.Combine(mapDir, "x64", configuration, "MapServer.exe");

            ProcessStartInfo startInfo = new ProcessStartInfo(executablePath)
            {
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            };

            startInfo.ArgumentList.Add("softExit");

            using Process process = Process.Start(startInfo) ?? throw new InvalidOperationException("Cannot start MapServer");

            try
            {
                Task<string> outputTask = process.StandardOutput.ReadToEndAsync();

                process.StandardInput.WriteLine(request);
                process.StandardInput.Close();

                await process.WaitForExitAsync().WaitAsync(timeout);

                Assert.AreEqual(0, process.ExitCode);

                string output = await outputTask;

                return output.TrimEnd('\r', '\n');
            }
            finally
            {
                if (!process.HasExited)
                {
                    process.Kill(true);
                    process.WaitForExit();
                }
            }
        }

        internal static async Task<string> GetResponseJson(string requestBody, string expectedMessageType, int seed)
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

        internal static string ReadElementInfoReference(string elementId)
        {
            string mapDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
            string referencePath = Path.Combine(mapDir, "tests", "MapServer.Tests", "ReferenceResponses", $"ElementInfo.France.{elementId}.json");

            return File.ReadAllText(referencePath);
        }
    }
}
