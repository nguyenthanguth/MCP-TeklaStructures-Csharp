using System.Collections.Generic;
using System.ComponentModel;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools that read and drive the Tekla Structures UI selection.</summary>
    [McpServerToolType]
    public sealed class SelectionTools
    {
        private readonly IToolExecutor _executor;
        private readonly ISelectionService _selection;

        public SelectionTools(IToolExecutor executor, ISelectionService selection)
        {
            _executor = executor;
            _selection = selection;
        }

        [McpServerTool, Description("Get all objects currently selected in the Tekla Structures UI.")]
        public string GetSelectedObjects() =>
            _executor.Execute(nameof(GetSelectedObjects), null, () =>
            {
                var objects = _selection.GetSelectedObjects();
                return new { count = objects.Count, objects };
            });

        [McpServerTool, Description("Select the given object ids in the Tekla Structures UI, replacing the current selection.")]
        public string SelectObjects([Description("Numeric IDs to select.")] int[] identifierIds) =>
            _executor.Execute(nameof(SelectObjects), new { identifierIds }, () => new { selected = _selection.SelectObjects(identifierIds) });

        [McpServerTool, Description("Clear the current selection in the Tekla Structures UI.")]
        public string ClearSelection() =>
            _executor.Execute(nameof(ClearSelection), null, () => new { cleared = _selection.ClearSelection() });
    }
}
