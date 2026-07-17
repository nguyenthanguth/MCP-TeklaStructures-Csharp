using System;
using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IGeometryService"/>
    public sealed class GeometryService : IGeometryService
    {
        private readonly ITeklaConnectionService _connection;

        public GeometryService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public SolidSummaryDto GetSolid(int identifierId)
        {
            var part = GetPartOrThrow(identifierId);
            var solid = part.GetSolid();

            int faceCount = 0, edgeCount = 0;
            var faces = solid.GetFaceEnumerator();
            while (faces.MoveNext()) faceCount++;
            var edges = solid.GetEdgeEnumerator();
            while (edges.MoveNext()) edgeCount++;

            return new SolidSummaryDto(TeklaObjectMapper.ToDto(solid), faceCount, edgeCount);
        }

        public BoundingBoxDto GetBoundingBox(int identifierId) => TeklaObjectMapper.ToDto(GetPartOrThrow(identifierId).GetSolid());

        public CoordinateSystemDto GetCoordinateSystem(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            return TeklaObjectMapper.ToDto(obj.GetCoordinateSystem());
        }

        public CenterLineDto GetCenterLine(int identifierId, bool withCutsFittings)
        {
            var part = GetPartOrThrow(identifierId);
            var points = new List<Point3dDto>();
            foreach (Point p in part.GetCenterLine(withCutsFittings))
                points.Add(TeklaObjectMapper.ToDto(p));
            return new CenterLineDto(points);
        }

        private Part GetPartOrThrow(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            if (obj is Part part) return part;
            throw new InvalidOperationException($"Object {identifierId} is a {obj.GetType().Name}, not a part — geometry queries require a Part.");
        }
    }
}
