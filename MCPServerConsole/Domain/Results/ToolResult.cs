using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace MCPServerConsole.Domain.Results
{
    /// <summary>Uniform success/error envelope returned by every MCP tool.</summary>
    public sealed class ToolResult
    {
        // Every tool response — this envelope and every DTO nested in Data — serializes
        // camelCase so the JSON is consistent regardless of whether a field came from a
        // C# record property or an inline anonymous object.
        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };

        public bool Success { get; init; }
        public object? Data { get; init; }
        public string? Error { get; init; }
        public long ElapsedMilliseconds { get; init; }

        public static ToolResult Ok(object? data, long elapsedMs = 0) =>
            new ToolResult { Success = true, Data = data, ElapsedMilliseconds = elapsedMs };

        public static ToolResult Fail(string error, long elapsedMs = 0) =>
            new ToolResult { Success = false, Error = error, ElapsedMilliseconds = elapsedMs };

        public string ToJson() => JsonConvert.SerializeObject(this, Formatting.Indented, SerializerSettings);
    }
}
