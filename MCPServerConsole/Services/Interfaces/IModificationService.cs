using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Mutates or removes existing objects in the open Tekla model.</summary>
    public interface IModificationService
    {
        /// <summary>Updates the given part's name/profile/material/class; any null argument is left unchanged.</summary>
        object ModifyPart(int identifierId, string? name, string? profile, string? material, string? @class);

        bool MoveObject(int identifierId, VectorDto translation);

        /// <summary>Rotates an object by <paramref name="angleDegrees"/> around <paramref name="axis"/> through <paramref name="pivot"/>.</summary>
        bool RotateObject(int identifierId, Point3dDto pivot, VectorDto axis, double angleDegrees);

        /// <summary>Copies an object, offsetting the copy by <paramref name="translation"/>, and returns the copy's DTO.</summary>
        object CopyObject(int identifierId, VectorDto translation);

        bool DeleteObject(int identifierId);
    }
}
