using System;
using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Utilities
{
    /// <summary>Parses the flat "[x1,y1,z1, x2,y2,z2, ...]" coordinate arrays used by several MCP tool parameters.</summary>
    public static class FlatCoordinates
    {
        public static IReadOnlyList<Point3dDto> ToPoints(double[] coordinates, int minPoints)
        {
            if (coordinates.Length % 3 != 0 || coordinates.Length < minPoints * 3)
                throw new ArgumentException($"coordinates must have >= {minPoints} points ({minPoints * 3} values) in groups of 3.");

            var points = new List<Point3dDto>();
            for (int i = 0; i < coordinates.Length; i += 3)
                points.Add(new Point3dDto(coordinates[i], coordinates[i + 1], coordinates[i + 2]));
            return points;
        }
    }
}
