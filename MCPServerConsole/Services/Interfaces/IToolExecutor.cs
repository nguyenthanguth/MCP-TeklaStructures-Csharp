using System;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>
    /// Runs an MCP tool's business logic with uniform timing, structured logging, and error
    /// handling, and returns the result serialized as the tool's final JSON response.
    /// This is the only place exceptions are caught — domain services are free to throw.
    /// </summary>
    public interface IToolExecutor
    {
        string Execute(string toolName, object? parameters, Func<object?> action);
    }
}
