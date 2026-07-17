using System;
using System.Collections.Generic;
using System.Linq;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Model;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IPropertyService"/>
    public sealed class PropertyService : IPropertyService
    {
        private readonly ITeklaConnectionService _connection;

        public PropertyService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public UserPropertyDto GetProperty(int identifierId, string attributeName)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            return ReadProperty(obj, attributeName);
        }

        public IReadOnlyList<UserPropertyDto> GetProperties(int identifierId, IEnumerable<string> attributeNames)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            return attributeNames.Select(a => ReadProperty(obj, a)).ToList();
        }

        public bool SetPropertyString(int identifierId, string attributeName, string value) =>
            SetAndCommit(identifierId, obj => obj.SetUserProperty(attributeName, value));

        public bool SetPropertyDouble(int identifierId, string attributeName, double value) =>
            SetAndCommit(identifierId, obj => obj.SetUserProperty(attributeName, value));

        public bool SetPropertyInt(int identifierId, string attributeName, int value) =>
            SetAndCommit(identifierId, obj => obj.SetUserProperty(attributeName, value));

        public UserPropertyDto GetUserProperty(int identifierId, string attributeName) => GetProperty(identifierId, attributeName);

        public bool SetUserProperty(int identifierId, string attributeName, string value) => SetPropertyString(identifierId, attributeName, value);

        public MaterialTakeOffDto GetMaterialTakeOff()
        {
            var model = _connection.GetConnectedModel();
            var e = model.GetModelObjectSelector().GetAllObjectsWithType(ModelObject.ModelObjectEnum.BEAM);

            var items = new List<TakeOffItemDto>();
            while (e.MoveNext())
            {
                if (e.Current is not Beam b) continue;
                double dx = b.EndPoint.X - b.StartPoint.X;
                double dy = b.EndPoint.Y - b.StartPoint.Y;
                double dz = b.EndPoint.Z - b.StartPoint.Z;
                double length = Math.Round(Math.Sqrt(dx * dx + dy * dy + dz * dz), 1);
                items.Add(new TakeOffItemDto(b.Identifier.ID, b.Type.ToString(), b.Name, b.Profile.ProfileString, b.Material.MaterialString, b.Class, length));
            }

            var summary = items
                .GroupBy(i => $"{i.Profile} | {i.Material}")
                .Select(g => new TakeOffSummaryDto(g.Key, g.Count(), g.Sum(i => i.LengthMm)))
                .OrderByDescending(s => s.Count)
                .ToList();

            return new MaterialTakeOffDto(items.Count, items, summary);
        }

        private static UserPropertyDto ReadProperty(ModelObject obj, string attributeName)
        {
            string stringValue = string.Empty;
            double doubleValue = 0;
            int intValue = 0;

            if (obj.GetUserProperty(attributeName, ref stringValue) && !string.IsNullOrEmpty(stringValue))
                return new UserPropertyDto(attributeName, stringValue, "string", true);
            if (obj.GetUserProperty(attributeName, ref doubleValue))
                return new UserPropertyDto(attributeName, doubleValue.ToString(), "double", true);
            if (obj.GetUserProperty(attributeName, ref intValue))
                return new UserPropertyDto(attributeName, intValue.ToString(), "int", true);

            return new UserPropertyDto(attributeName, null, "notFound", false);
        }

        private bool SetAndCommit(int identifierId, Func<ModelObject, bool> setter)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            var ok = setter(obj) && obj.Modify();
            if (ok) model.CommitChanges();
            return ok;
        }
    }
}
