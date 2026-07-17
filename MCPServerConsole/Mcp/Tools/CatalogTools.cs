using System.ComponentModel;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools for reading Tekla's profile, material, and bolt catalogs.</summary>
    [McpServerToolType]
    public sealed class CatalogTools
    {
        private readonly IToolExecutor _executor;
        private readonly ICatalogService _catalog;

        public CatalogTools(IToolExecutor executor, ICatalogService catalog)
        {
            _executor = executor;
            _catalog = catalog;
        }

        [McpServerTool, Description("List profiles from the Tekla profile catalog.")]
        public string GetProfiles([Description("Max profiles to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetProfiles), new { maxCount }, () =>
            {
                var profiles = _catalog.GetProfiles(maxCount);
                return new { count = profiles.Count, profiles };
            });

        [McpServerTool, Description("List materials from the Tekla material catalog.")]
        public string GetMaterials([Description("Max materials to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetMaterials), new { maxCount }, () =>
            {
                var materials = _catalog.GetMaterials(maxCount);
                return new { count = materials.Count, materials };
            });

        [McpServerTool, Description("Check whether a profile name is usable in this model (library catalog or parametric syntax). Call before create_beam/create_column to avoid silent insert failures.")]
        public string ValidateProfile([Description("Profile name, e.g. HEA200 or 300*150.")] string profileName) =>
            _executor.Execute(nameof(ValidateProfile), new { profileName }, () => _catalog.ValidateProfile(profileName));

        [McpServerTool, Description("Check whether a material name exists in this model's material catalog.")]
        public string ValidateMaterial([Description("Material name, e.g. S355.")] string materialName) =>
            _executor.Execute(nameof(ValidateMaterial), new { materialName }, () => _catalog.ValidateMaterial(materialName));

        [McpServerTool, Description("List bolt standards/sizes from the Tekla bolt catalog.")]
        public string GetBoltCatalog([Description("Max entries to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetBoltCatalog), new { maxCount }, () =>
            {
                var bolts = _catalog.GetBoltCatalog(maxCount);
                return new { count = bolts.Count, bolts };
            });
    }
}
