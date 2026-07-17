using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Reads and writes built-in and user-defined attributes (UDAs) on model objects.</summary>
    public interface IPropertyService
    {
        UserPropertyDto GetProperty(int identifierId, string attributeName);
        IReadOnlyList<UserPropertyDto> GetProperties(int identifierId, IEnumerable<string> attributeNames);
        bool SetPropertyString(int identifierId, string attributeName, string value);
        bool SetPropertyDouble(int identifierId, string attributeName, double value);
        bool SetPropertyInt(int identifierId, string attributeName, int value);

        /// <summary>Alias of <see cref="GetProperty"/> — Tekla exposes no separate built-in/user-defined property channel beyond UDAs.</summary>
        UserPropertyDto GetUserProperty(int identifierId, string attributeName);
        bool SetUserProperty(int identifierId, string attributeName, string value);

        MaterialTakeOffDto GetMaterialTakeOff();
    }
}
