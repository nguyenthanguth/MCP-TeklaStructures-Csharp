using System;
using System.IO;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Model.Operations;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IToolLogger"/>
    public sealed class ToolLogger : IToolLogger
    {
        private readonly object _fileLock = new object();
        private readonly string _logFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "mcp_server.log");

        public void Log(string message)
        {
            var line = $"[MCP-Tekla] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

            Console.Error.WriteLine(line);
            WriteToFile(line);

            try { Operation.DisplayPrompt(line); }
            catch { /* Tekla not running: prompt bar unavailable, non-fatal */ }
        }

        public void LogToolExecution(string toolName, string parametersJson, bool success, long elapsedMilliseconds, string? error)
        {
            var status = success ? "OK" : "FAILED";
            var message = $"tool={toolName} status={status} elapsedMs={elapsedMilliseconds} params={parametersJson}";
            if (!success && error != null)
                message += $" error={error}";
            Log(message);
        }

        private void WriteToFile(string line)
        {
            try
            {
                lock (_fileLock)
                {
                    var dir = Path.GetDirectoryName(_logFilePath);
                    if (dir != null && !Directory.Exists(dir))
                        Directory.CreateDirectory(dir);
                    File.AppendAllText(_logFilePath, line + Environment.NewLine);
                }
            }
            catch { /* Never crash the server on a logging failure */ }
        }
    }
}
