using System.Collections.Generic;

namespace MCPServerConsole.Domain.Dto
{
    public sealed record PolyBeamDto(int Id, string Name, string Type, string Profile, string Material, string Class, string Finish, IReadOnlyList<Point3dDto> ContourPoints);
}
