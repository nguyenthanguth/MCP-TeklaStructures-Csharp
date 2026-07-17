using System.ComponentModel;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools for verifying and inspecting the Tekla Structures connection.</summary>
    [McpServerToolType]
    public sealed class ConnectionTools
    {
        private readonly IToolExecutor _executor;
        private readonly ITeklaConnectionService _connection;
        private readonly IModelQueryService _modelQuery;

        public ConnectionTools(IToolExecutor executor, ITeklaConnectionService connection, IModelQueryService modelQuery)
        {
            _executor = executor;
            _connection = connection;
            _modelQuery = modelQuery;
        }

        [McpServerTool, Description("Check if Tekla Structures is running and a model is open.")]
        public string IsConnected() =>
            _executor.Execute(nameof(IsConnected), null, () => new { connected = _connection.IsConnected() });

        [McpServerTool, Description("Verify the connection to Tekla Structures and return the open model's info. Tekla's Open API has no persistent session handle, so 'connecting' means confirming a model is reachable right now.")]
        public string ConnectModel() =>
            _executor.Execute(nameof(ConnectModel), null, () => _modelQuery.GetModelInfo());

        [McpServerTool, Description("No-op acknowledgement: Tekla's Open API opens a fresh connection per call and holds no session to release.")]
        public string DisconnectModel() =>
            _executor.Execute(nameof(DisconnectModel), null, () => new { disconnected = true });
    }
}
