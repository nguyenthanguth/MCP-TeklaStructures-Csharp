using System.ComponentModel;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools for reading and writing built-in/user-defined attributes on model objects.</summary>
    [McpServerToolType]
    public sealed class PropertyTools
    {
        private readonly IToolExecutor _executor;
        private readonly IPropertyService _properties;

        public PropertyTools(IToolExecutor executor, IPropertyService properties)
        {
            _executor = executor;
            _properties = properties;
        }

        [McpServerTool, Description("Get a single attribute value (string/double/int) from a Tekla model object.")]
        public string GetProperty(
            [Description("Object ID.")] int identifierId,
            [Description("Attribute name, e.g. COMMENT.")] string attributeName) =>
            _executor.Execute(nameof(GetProperty), new { identifierId, attributeName }, () => _properties.GetProperty(identifierId, attributeName));

        [McpServerTool, Description("Get several attribute values at once from a single Tekla model object.")]
        public string GetProperties(
            [Description("Object ID.")] int identifierId,
            [Description("Attribute names to read.")] string[] attributeNames) =>
            _executor.Execute(nameof(GetProperties), new { identifierId, attributeNames }, () =>
            {
                var properties = _properties.GetProperties(identifierId, attributeNames);
                return new { count = properties.Count, properties };
            });

        [McpServerTool, Description("Set a string attribute on a Tekla model object.")]
        public string SetProperty(
            [Description("Object ID.")] int identifierId,
            [Description("Attribute name.")] string attributeName,
            [Description("String value to set.")] string value) =>
            _executor.Execute(nameof(SetProperty), new { identifierId, attributeName, value }, () =>
                new { ok = _properties.SetPropertyString(identifierId, attributeName, value), identifierId, attributeName, value });

        [McpServerTool, Description("Set a numeric (double) attribute on a Tekla model object.")]
        public string SetPropertyDouble(
            [Description("Object ID.")] int identifierId,
            [Description("Attribute name.")] string attributeName,
            [Description("Numeric value to set.")] double value) =>
            _executor.Execute(nameof(SetPropertyDouble), new { identifierId, attributeName, value }, () =>
                new { ok = _properties.SetPropertyDouble(identifierId, attributeName, value), identifierId, attributeName, value });

        [McpServerTool, Description("Get a user-defined attribute (UDA) value from a Tekla model object. Alias of get_property.")]
        public string GetUserProperty(
            [Description("Object ID.")] int identifierId,
            [Description("UDA name, e.g. COMMENT.")] string attributeName) =>
            _executor.Execute(nameof(GetUserProperty), new { identifierId, attributeName }, () => _properties.GetUserProperty(identifierId, attributeName));

        [McpServerTool, Description("Set a string user-defined attribute (UDA) on a Tekla model object. Alias of set_property.")]
        public string SetUserProperty(
            [Description("Object ID.")] int identifierId,
            [Description("UDA name.")] string attributeName,
            [Description("String value to set.")] string value) =>
            _executor.Execute(nameof(SetUserProperty), new { identifierId, attributeName, value }, () =>
                new { ok = _properties.SetUserProperty(identifierId, attributeName, value), identifierId, attributeName, value });

        [McpServerTool, Description("Material take-off: lists all beams/columns with profile, material, and calculated length. Includes summary grouped by profile+material.")]
        public string GetMaterialTakeOff() =>
            _executor.Execute(nameof(GetMaterialTakeOff), null, () => _properties.GetMaterialTakeOff());
    }
}
