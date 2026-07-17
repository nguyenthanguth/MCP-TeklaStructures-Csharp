using System;
using System.Diagnostics;
using MCPServerConsole.Domain.Results;
using MCPServerConsole.Services.Interfaces;
using Newtonsoft.Json;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IToolExecutor"/>
    public sealed class ToolExecutor : IToolExecutor
    {
        private readonly IToolLogger _logger;

        public ToolExecutor(IToolLogger logger)
        {
            _logger = logger;
        }

        public string Execute(string toolName, object? parameters, Func<object?> action)
        {
            var stopwatch = Stopwatch.StartNew();
            var parametersJson = SafeSerialize(parameters);

            try
            {
                var data = action();
                stopwatch.Stop();
                _logger.LogToolExecution(toolName, parametersJson, true, stopwatch.ElapsedMilliseconds, null);
                return ToolResult.Ok(data, stopwatch.ElapsedMilliseconds).ToJson();
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogToolExecution(toolName, parametersJson, false, stopwatch.ElapsedMilliseconds, ex.Message);
                return ToolResult.Fail(ex.Message, stopwatch.ElapsedMilliseconds).ToJson();
            }
        }

        private static string SafeSerialize(object? parameters)
        {
            try { return JsonConvert.SerializeObject(parameters); }
            catch { return "{}"; }
        }
    }
}
