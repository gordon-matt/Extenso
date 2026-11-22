using AutoMapper;
using AutoMapper.QueryableExtensions;

using Extenso.KendoGridBinder.AutoMapperExtensions;

namespace Extenso.KendoGridBinder;

/// <summary>
/// Applies a Kendo UI grid request to an <see cref="IQueryable"/> and maps the rows with AutoMapper.
/// </summary>
public class KendoGridQueryableHelper
{
    private readonly AutoMapperUtils _autoMapperUtils;
    private readonly MapperConfiguration _mapperConfiguration;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes the helper from an AutoMapper configuration used to project entities to view models.
    /// </summary>
    /// <param name="mapperConfiguration">The configuration that contains the entity-to-view-model maps and is used to create the mapper.</param>
    public KendoGridQueryableHelper(MapperConfiguration mapperConfiguration)
    {
        _mapperConfiguration = mapperConfiguration;
        _autoMapperUtils = new AutoMapperUtils(mapperConfiguration);
        _mapper = mapperConfiguration.CreateMapper();
    }

    /// <summary>
    /// Filters, sorts, pages, groups, and aggregates <paramref name="query"/> and returns the Kendo grid response.
    /// </summary>
    /// <typeparam name="TEntity">The entity type of <paramref name="query"/>.</typeparam>
    /// <typeparam name="TViewModel">The view-model type placed in the response.</typeparam>
    /// <param name="query">The source query the request is applied to.</param>
    /// <param name="request">The Kendo request that supplies filter, sort, paging, group, and aggregate values.</param>
    /// <param name="includes">Navigation paths added to the dynamic LINQ projection when the request groups or aggregates. <see langword="null"/> adds none.</param>
    /// <param name="mappings">Extra view-model field names mapped to entity paths. AutoMapper custom maps are added to this dictionary.</param>
    /// <param name="conversion">
    /// Materializes the filtered query as view models.
    /// When <see langword="null"/>, matching types are cast and different types are mapped with AutoMapper.
    /// </param>
    /// <param name="canUseAutoMapperProjection">
    /// When <see langword="true"/> and <paramref name="conversion"/> is <see langword="null"/>, different types are projected with ProjectTo.
    /// When <see langword="false"/>, they are mapped in memory. Matching types are cast either way.
    /// </param>
    /// <returns>The grid response, including the filtered total and either a page of view models or grouped rows.</returns>
    public KendoGrid<TEntity, TViewModel> ToKendoGridEx<TEntity, TViewModel>(IQueryable<TEntity> query,
        KendoGridBaseRequest request,
        IEnumerable<string> includes = null,
        Dictionary<string, MapExpression<TEntity>> mappings = null,
        Func<IQueryable<TEntity>, IEnumerable<TViewModel>> conversion = null,
        bool canUseAutoMapperProjection = false)
    {
        var mappings2 = _autoMapperUtils.GetModelMappings<TEntity, TViewModel>(mappings);
        var conversion2 = conversion ?? GetAutoMapperConversion<TEntity, TViewModel>(canUseAutoMapperProjection);

        return new KendoGrid<TEntity, TViewModel>(request, query, mappings2, conversion2, includes);
    }

    /// <summary>
    /// Applies <paramref name="request"/> to <paramref name="query"/> and returns the page of view models.
    /// </summary>
    /// <typeparam name="TEntity">The entity type of <paramref name="query"/>.</typeparam>
    /// <typeparam name="TViewModel">The view-model type to return.</typeparam>
    /// <param name="query">The source query the request is applied to.</param>
    /// <param name="request">The Kendo request that supplies filter, sort, paging, group, and aggregate values.</param>
    /// <param name="includes">Navigation paths added to the dynamic LINQ projection when the request groups or aggregates. <see langword="null"/> adds none.</param>
    /// <param name="mappings">Extra view-model field names mapped to entity paths. AutoMapper custom maps are added to this dictionary.</param>
    /// <param name="conversion">
    /// Materializes the filtered query as view models.
    /// When <see langword="null"/>, matching types are cast and different types are mapped with AutoMapper.
    /// </param>
    /// <param name="canUseAutoMapperProjection">
    /// When <see langword="true"/> and <paramref name="conversion"/> is <see langword="null"/>, different types are projected with ProjectTo.
    /// When <see langword="false"/>, they are mapped in memory. Matching types are cast either way.
    /// </param>
    /// <returns>The page of view models, or <see langword="null"/> when <paramref name="request"/> groups the rows.</returns>
    public IEnumerable<TViewModel> FilterBy<TEntity, TViewModel>(IQueryable<TEntity> query,
        KendoGridBaseRequest request,
        IEnumerable<string> includes = null,
        Dictionary<string, MapExpression<TEntity>> mappings = null,
        Func<IQueryable<TEntity>, IEnumerable<TViewModel>> conversion = null,
        bool canUseAutoMapperProjection = false)
    {
        var mappings2 = _autoMapperUtils.GetModelMappings<TEntity, TViewModel>(mappings);
        var conversion2 = conversion ?? GetAutoMapperConversion<TEntity, TViewModel>(canUseAutoMapperProjection);

        return new KendoGrid<TEntity, TViewModel>(request, query, mappings2, conversion2, includes).Data;
    }

    private Func<IQueryable<TEntity>, IEnumerable<TViewModel>> GetAutoMapperConversion<TEntity, TViewModel>(bool canUseAutoMapperProjection = false)
    {
        Func<IQueryable<TEntity>, IEnumerable<TViewModel>> conversion;

        if (AutoMapperUtils.SameTypes<TEntity, TViewModel>())
        {
            conversion = q => q.Cast<TViewModel>().ToList();
        }
        else
        {
            // https://github.com/AutoMapper/AutoMapper/issues/362
            // The idea behind Project().To is to be passed to a query provider like EF or NHibernate that will then do the appropriate SQL creation,
            // not necessarily that the in-memory-execution will work.
            // Project.To has a TON of limitations as it's built explicitly for real query providers, and only does things like MapFrom etc.
            // To put it another way - don't use Project.To unless you're passing that to EF or NH or another DB query provider that knows what to do with the expression tree.
            conversion = canUseAutoMapperProjection
                ? (q => q.ProjectTo<TViewModel>(_mapperConfiguration).AsEnumerable())
                : _mapper.Map<IEnumerable<TViewModel>>;
        }

        return conversion;
    }
}