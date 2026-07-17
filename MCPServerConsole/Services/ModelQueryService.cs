using System;
using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Model;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IModelQueryService"/>
    public sealed class ModelQueryService : IModelQueryService
    {
        private readonly ITeklaConnectionService _connection;

        public ModelQueryService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public ModelInfoDto GetModelInfo()
        {
            var info = _connection.GetConnectedModel().GetInfo();
            return new ModelInfoDto(info.ModelName, info.ModelPath, info.CurrentPhase.ToString());
        }

        public ModelStatisticsDto GetModelStatistics()
        {
            var model = _connection.GetConnectedModel();
            int beams = 0, columns = 0, plates = 0, bolts = 0, rebars = 0, other = 0;
            var e = model.GetModelObjectSelector().GetAllObjects();
            while (e.MoveNext())
            {
                switch (e.Current)
                {
                    case Beam b when b.Type == Beam.BeamTypeEnum.BEAM: beams++; break;
                    case Beam: columns++; break;
                    case ContourPlate: plates++; break;
                    case BoltGroup: bolts++; break;
                    case SingleRebar or RebarGroup or RebarSet: rebars++; break;
                    default: other++; break;
                }
            }
            return new ModelStatisticsDto(beams, columns, plates, bolts, rebars, other, beams + columns + plates + bolts + rebars + other);
        }

        public object GetObject(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            return TeklaObjectMapper.ToDynamicDto(_connection.GetObjectOrThrow(model, identifierId));
        }

        public IReadOnlyList<object> GetObjects(int maxCount)
        {
            var model = _connection.GetConnectedModel();
            var e = model.GetModelObjectSelector().GetAllObjects();
            var list = new List<object>();
            while (e.MoveNext() && list.Count < maxCount)
                if (e.Current is ModelObject obj)
                    list.Add(TeklaObjectMapper.ToDynamicDto(obj));
            return list;
        }

        public object GetPart(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            return obj switch
            {
                Beam b => TeklaObjectMapper.ToDto(b),
                ContourPlate p => TeklaObjectMapper.ToDto(p),
                _ => throw new InvalidOperationException($"Object {identifierId} is a {obj.GetType().Name}, not a part.")
            };
        }

        public BeamDto GetBeam(int identifierId) => GetTyped<Beam, BeamDto>(identifierId, TeklaObjectMapper.ToDto);
        public PlateDto GetPlate(int identifierId) => GetTyped<ContourPlate, PlateDto>(identifierId, TeklaObjectMapper.ToDto);
        public BoltArrayDto GetBolt(int identifierId) => GetTyped<BoltArray, BoltArrayDto>(identifierId, TeklaObjectMapper.ToDto);

        public RebarDto GetRebar(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            return obj switch
            {
                SingleRebar r => TeklaObjectMapper.ToDto(r),
                RebarGroup g => TeklaObjectMapper.ToDto(g),
                RebarSet s => TeklaObjectMapper.ToDto(s),
                _ => throw new InvalidOperationException($"Object {identifierId} is a {obj.GetType().Name}, not a reinforcement.")
            };
        }

        public IReadOnlyList<BeamDto> GetBeams(int maxCount) =>
            QueryByType(ModelObject.ModelObjectEnum.BEAM, maxCount, (Beam b) => b.Type == Beam.BeamTypeEnum.BEAM, TeklaObjectMapper.ToDto);

        public IReadOnlyList<BeamDto> GetColumns(int maxCount) =>
            QueryByType(ModelObject.ModelObjectEnum.BEAM, maxCount, (Beam b) => b.Type == Beam.BeamTypeEnum.COLUMN, TeklaObjectMapper.ToDto);

        public IReadOnlyList<PlateDto> GetPlates(int maxCount) =>
            QueryByType<ContourPlate, PlateDto>(ModelObject.ModelObjectEnum.CONTOURPLATE, maxCount, _ => true, TeklaObjectMapper.ToDto);

        public IReadOnlyList<BoltArrayDto> GetBoltArrays(int maxCount) =>
            QueryByType<BoltArray, BoltArrayDto>(ModelObject.ModelObjectEnum.BOLT_ARRAY, maxCount, _ => true, TeklaObjectMapper.ToDto);

        public IReadOnlyList<RebarDto> GetRebars(int maxCount)
        {
            var model = _connection.GetConnectedModel();
            var result = new List<RebarDto>();

            void Collect<T>(ModelObject.ModelObjectEnum type, Func<T, RebarDto> map) where T : ModelObject
            {
                if (result.Count >= maxCount) return;
                var e = model.GetModelObjectSelector().GetAllObjectsWithType(type);
                while (e.MoveNext() && result.Count < maxCount)
                    if (e.Current is T typed)
                        result.Add(map(typed));
            }

            Collect<SingleRebar>(ModelObject.ModelObjectEnum.SINGLEREBAR, TeklaObjectMapper.ToDto);
            Collect<RebarGroup>(ModelObject.ModelObjectEnum.REBARGROUP, TeklaObjectMapper.ToDto);
            Collect<RebarSet>(ModelObject.ModelObjectEnum.REBAR_SET, TeklaObjectMapper.ToDto);
            return result;
        }

        public IReadOnlyList<object> GetObjectsByBoundingBox(Point3dDto minPoint, Point3dDto maxPoint, int maxCount)
        {
            var model = _connection.GetConnectedModel();
            var e = model.GetModelObjectSelector().GetObjectsByBoundingBox(
                new Tekla.Structures.Geometry3d.Point(minPoint.X, minPoint.Y, minPoint.Z),
                new Tekla.Structures.Geometry3d.Point(maxPoint.X, maxPoint.Y, maxPoint.Z));
            return CollectDynamic(e, maxCount);
        }

        public IReadOnlyList<object> GetObjectsByFilterName(string filterName, int maxCount)
        {
            var model = _connection.GetConnectedModel();
            var e = model.GetModelObjectSelector().GetObjectsByFilterName(filterName);
            return CollectDynamic(e, maxCount);
        }

        public object GetAssembly(int partId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, partId);
            if (obj is not Part part)
                throw new InvalidOperationException($"Object {partId} is a {obj.GetType().Name}, not a part.");

            var assembly = part.GetAssembly()
                           ?? throw new InvalidOperationException($"Part {partId} has no assembly.");

            var secondaries = new List<object>();
            foreach (var secondary in assembly.GetSecondaries())
                if (secondary is ModelObject secondaryObject)
                    secondaries.Add(TeklaObjectMapper.ToObjectRefDto(secondaryObject));

            return new
            {
                assemblyId = assembly.Identifier.ID,
                mainPart = assembly.GetMainPart() is ModelObject main ? TeklaObjectMapper.ToObjectRefDto(main) : null,
                secondaryCount = secondaries.Count,
                secondaries
            };
        }

        private static List<object> CollectDynamic(ModelObjectEnumerator e, int maxCount)
        {
            var list = new List<object>();
            while (e.MoveNext() && list.Count < maxCount)
                if (e.Current is ModelObject obj)
                    list.Add(TeklaObjectMapper.ToDynamicDto(obj));
            return list;
        }

        private TDto GetTyped<TModel, TDto>(int identifierId, Func<TModel, TDto> map) where TModel : ModelObject
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            if (obj is TModel typed) return map(typed);
            throw new InvalidOperationException($"Object {identifierId} is a {obj.GetType().Name}, not a {typeof(TModel).Name}.");
        }

        private List<TDto> QueryByType<TModel, TDto>(
            ModelObject.ModelObjectEnum type,
            int maxCount,
            Func<TModel, bool> predicate,
            Func<TModel, TDto> map) where TModel : ModelObject
        {
            var model = _connection.GetConnectedModel();
            var e = model.GetModelObjectSelector().GetAllObjectsWithType(type);
            var list = new List<TDto>();
            while (e.MoveNext() && list.Count < maxCount)
                if (e.Current is TModel typed && predicate(typed))
                    list.Add(map(typed));
            return list;
        }
    }
}
