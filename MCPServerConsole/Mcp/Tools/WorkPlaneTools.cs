using System.ComponentModel;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools for reading and changing the Tekla work plane (transformation plane).</summary>
    [McpServerToolType]
    public sealed class WorkPlaneTools
    {
        private readonly IToolExecutor _executor;
        private readonly IWorkPlaneService _workPlane;

        public WorkPlaneTools(IToolExecutor executor, IWorkPlaneService workPlane)
        {
            _executor = executor;
            _workPlane = workPlane;
        }

        [McpServerTool, Description("Get the current work plane in global coordinates. All other tools' coordinates are expressed in this plane.")]
        public string GetWorkPlane() =>
            _executor.Execute(nameof(GetWorkPlane), null, () => _workPlane.GetWorkPlane());

        [McpServerTool, Description("Set the work plane from an origin point and X/Y axis direction vectors (global coordinates).")]
        public string SetWorkPlane(
            [Description("Origin X (mm).")] double originX,
            [Description("Origin Y (mm).")] double originY,
            [Description("Origin Z (mm).")] double originZ,
            [Description("X axis direction X component.")] double axisXx,
            [Description("X axis direction Y component.")] double axisXy,
            [Description("X axis direction Z component.")] double axisXz,
            [Description("Y axis direction X component.")] double axisYx,
            [Description("Y axis direction Y component.")] double axisYy,
            [Description("Y axis direction Z component.")] double axisYz) =>
            _executor.Execute(nameof(SetWorkPlane), new { originX, originY, originZ, axisXx, axisXy, axisXz, axisYx, axisYy, axisYz }, () =>
                new
                {
                    changed = _workPlane.SetWorkPlane(
                        new Point3dDto(originX, originY, originZ),
                        new VectorDto(axisXx, axisXy, axisXz),
                        new VectorDto(axisYx, axisYy, axisYz))
                });

        [McpServerTool, Description("Reset the work plane to the global coordinate system.")]
        public string ResetWorkPlaneToGlobal() =>
            _executor.Execute(nameof(ResetWorkPlaneToGlobal), null, () => new { changed = _workPlane.ResetWorkPlaneToGlobal() });
    }
}
