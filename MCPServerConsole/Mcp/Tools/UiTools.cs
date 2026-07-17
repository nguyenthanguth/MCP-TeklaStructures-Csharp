using System.ComponentModel;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools that drive interactive Tekla Structures UI operations.</summary>
    [McpServerToolType]
    public sealed class UiTools
    {
        private readonly IToolExecutor _executor;
        private readonly IUiService _ui;

        public UiTools(IToolExecutor executor, IUiService ui)
        {
            _executor = executor;
            _ui = ui;
        }

        [McpServerTool, Description("Prompt the user in Tekla to pick a single object in the model view; blocks until they pick or cancel.")]
        public string PickObject([Description("Prompt shown to the user.")] string prompt = "Pick an object") =>
            _executor.Execute(nameof(PickObject), new { prompt }, () => _ui.PickObject(prompt));

        [McpServerTool, Description("Prompt the user in Tekla to pick a single point in the model view; blocks until they pick or cancel.")]
        public string PickPoint([Description("Prompt shown to the user.")] string prompt = "Pick a point") =>
            _executor.Execute(nameof(PickPoint), new { prompt }, () => _ui.PickPoint(prompt));

        [McpServerTool, Description("Highlight a model object in the Tekla Structures UI.")]
        public string HighlightObject([Description("Numeric ID of the object.")] int identifierId) =>
            _executor.Execute(nameof(HighlightObject), new { identifierId }, () => new { highlighted = _ui.HighlightObject(identifierId) });

        [McpServerTool, Description("Zoom the active Tekla view to a model object's bounding box.")]
        public string ZoomToObject([Description("Numeric ID of the object.")] int identifierId) =>
            _executor.Execute(nameof(ZoomToObject), new { identifierId }, () => new { zoomed = _ui.ZoomToObject(identifierId) });
    }
}
