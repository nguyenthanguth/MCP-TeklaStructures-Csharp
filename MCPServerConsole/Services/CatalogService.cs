using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Catalogs;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="ICatalogService"/>
    public sealed class CatalogService : ICatalogService
    {
        private readonly ITeklaConnectionService _connection;

        public CatalogService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public IReadOnlyList<ProfileItemDto> GetProfiles(int maxCount)
        {
            _connection.GetConnectedModel();
            var e = new CatalogHandler().GetProfileItems();
            var list = new List<ProfileItemDto>();
            while (e.MoveNext() && list.Count < maxCount)
            {
                var item = e.Current;
                list.Add(new ProfileItemDto(
                    item.ParameterString,
                    item.ProfileItemType.ToString(),
                    item.ProfileItemSubType.ToString(),
                    item.NumberOfCrossSections,
                    item.IsSketchedUserParametric || item.IsMultiCrossSectionUserParametric));
            }
            return list;
        }

        public IReadOnlyList<MaterialItemDto> GetMaterials(int maxCount)
        {
            _connection.GetConnectedModel();
            var e = new CatalogHandler().GetMaterialItems();
            var list = new List<MaterialItemDto>();
            while (e.MoveNext() && list.Count < maxCount)
            {
                var item = e.Current;
                list.Add(new MaterialItemDto(item.MaterialName, item.Type.ToString(), item.DesignCode, item.ModulusOfElasticity, item.ProfileDensity, item.PlateDensity));
            }
            return list;
        }

        public ProfileValidationDto ValidateProfile(string profileName)
        {
            _connection.GetConnectedModel();
            if (new LibraryProfileItem().Select(profileName))
                return new ProfileValidationDto(profileName, true, "library");
            if (new ParametricProfileItem().Select(profileName))
                return new ProfileValidationDto(profileName, true, "parametric");
            return new ProfileValidationDto(profileName, false, "notFound");
        }

        public MaterialValidationDto ValidateMaterial(string materialName)
        {
            _connection.GetConnectedModel();
            return new MaterialValidationDto(materialName, new MaterialItem().Select(materialName));
        }

        public IReadOnlyList<BoltItemDto> GetBoltCatalog(int maxCount)
        {
            _connection.GetConnectedModel();
            var e = new CatalogHandler().GetBoltItems();
            var list = new List<BoltItemDto>();
            while (e.MoveNext() && list.Count < maxCount)
            {
                var item = e.Current;
                list.Add(new BoltItemDto(item.Standard, item.Size, item.Type.ToString(), item.Lengths));
            }
            return list;
        }
    }
}
