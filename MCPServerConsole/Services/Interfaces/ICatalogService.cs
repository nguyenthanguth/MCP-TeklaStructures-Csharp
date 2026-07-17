using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Reads Tekla's profile, material, and bolt catalogs.</summary>
    public interface ICatalogService
    {
        IReadOnlyList<ProfileItemDto> GetProfiles(int maxCount);
        IReadOnlyList<MaterialItemDto> GetMaterials(int maxCount);
        IReadOnlyList<BoltItemDto> GetBoltCatalog(int maxCount);

        /// <summary>Checks whether a profile name resolves in this model — first the library catalog, then parametric syntax.</summary>
        ProfileValidationDto ValidateProfile(string profileName);

        /// <summary>Checks whether a material name exists in this model's material catalog.</summary>
        MaterialValidationDto ValidateMaterial(string materialName);
    }
}
