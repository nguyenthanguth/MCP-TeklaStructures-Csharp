namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>
    /// Writes diagnostic output to stderr, a rolling log file, and (when Tekla is running)
    /// the Tekla prompt bar. stdout is reserved for the MCP stdio transport and must never
    /// be written to by this logger.
    /// </summary>
    public interface IToolLogger
    {
        void Log(string message);

        /// <summary>Logs a single structured tool invocation: name, parameters, outcome, and duration.</summary>
        void LogToolExecution(string toolName, string parametersJson, bool success, long elapsedMilliseconds, string? error);
    }
}
