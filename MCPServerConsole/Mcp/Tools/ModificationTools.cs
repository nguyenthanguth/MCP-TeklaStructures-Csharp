using System.ComponentModel;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools that mutate or remove existing objects in the open Tekla model.</summary>
    [McpServerToolType]
    public sealed class ModificationTools
    {
        private readonly IToolExecutor _executor;
        private readonly IModificationService _modification;

        public ModificationTools(IToolExecutor executor, IModificationService modification)
        {
            _executor = executor;
            _modification = modification;
        }

        [McpServerTool, Description("Update a part's name, profile, material, and/or class. Omit a parameter to leave it unchanged.")]
        public string ModifyPart(
            [Description("Numeric ID of the part.")] int identifierId,
            [Description("New name, or omit to leave unchanged.")] string? name = null,
            [Description("New profile string, or omit to leave unchanged.")] string? profile = null,
            [Description("New material string, or omit to leave unchanged.")] string? material = null,
            [Description("New class (color), or omit to leave unchanged.")] string? @class = null) =>
            _executor.Execute(nameof(ModifyPart), new { identifierId, name, profile, material, @class }, () =>
                _modification.ModifyPart(identifierId, name, profile, material, @class));

        [McpServerTool, Description("Move an object by a translation vector.")]
        public string MoveObject(
            [Description("Numeric ID of the object.")] int identifierId,
            [Description("Translation X (mm).")] double dx,
            [Description("Translation Y (mm).")] double dy,
            [Description("Translation Z (mm).")] double dz) =>
            _executor.Execute(nameof(MoveObject), new { identifierId, dx, dy, dz }, () =>
                new { moved = _modification.MoveObject(identifierId, new VectorDto(dx, dy, dz)) });

        [McpServerTool, Description("Rotate an object by an angle (degrees) around an axis passing through a pivot point.")]
        public string RotateObject(
            [Description("Numeric ID of the object.")] int identifierId,
            [Description("Pivot X (mm).")] double pivotX,
            [Description("Pivot Y (mm).")] double pivotY,
            [Description("Pivot Z (mm).")] double pivotZ,
            [Description("Rotation axis X component.")] double axisX,
            [Description("Rotation axis Y component.")] double axisY,
            [Description("Rotation axis Z component.")] double axisZ,
            [Description("Rotation angle in degrees.")] double angleDegrees) =>
            _executor.Execute(nameof(RotateObject), new { identifierId, pivotX, pivotY, pivotZ, axisX, axisY, axisZ, angleDegrees }, () =>
                new { rotated = _modification.RotateObject(identifierId, new Point3dDto(pivotX, pivotY, pivotZ), new VectorDto(axisX, axisY, axisZ), angleDegrees) });

        [McpServerTool, Description("Copy an object, offsetting the copy by a translation vector.")]
        public string CopyObject(
            [Description("Numeric ID of the object.")] int identifierId,
            [Description("Translation X (mm).")] double dx,
            [Description("Translation Y (mm).")] double dy,
            [Description("Translation Z (mm).")] double dz) =>
            _executor.Execute(nameof(CopyObject), new { identifierId, dx, dy, dz }, () =>
                _modification.CopyObject(identifierId, new VectorDto(dx, dy, dz)));

        [McpServerTool, Description("Delete a model object by its numeric identifier ID.")]
        public string DeleteObject([Description("Numeric ID of the object.")] int identifierId) =>
            _executor.Execute(nameof(DeleteObject), new { identifierId }, () =>
                new { deleted = _modification.DeleteObject(identifierId), identifierId });
    }
}
