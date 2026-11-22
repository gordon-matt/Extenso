using AutoMapper;
using AutoMapper.Internal;
using Extenso.KendoGridBinder.Extensions;

namespace Extenso.KendoGridBinder.AutoMapperExtensions;

/// <summary>
/// Reads AutoMapper type maps and turns custom member maps into the field paths used by a Kendo grid.
/// </summary>
public class AutoMapperUtils
{
    private readonly MapperConfiguration _mapperConfiguration;

    /// <summary>
    /// Initializes the helper with the configuration whose type maps supply entity paths.
    /// </summary>
    /// <param name="mapperConfiguration">The AutoMapper configuration to read. The grid uses it to find the map from entity to view model.</param>
    public AutoMapperUtils(MapperConfiguration mapperConfiguration)
    {
        _mapperConfiguration = mapperConfiguration;
    }

    /// <summary>
    /// Builds a dictionary from view-model member name to the entity path the grid should filter, sort, or group by.
    /// </summary>
    /// <typeparam name="TEntity">The entity type mapped from.</typeparam>
    /// <typeparam name="TViewModel">The view-model type mapped to.</typeparam>
    /// <param name="mappings">
    /// Existing entries to keep. Entries already present are not replaced.
    /// When <see langword="null"/>, a new dictionary is created once a type map is found.
    /// </param>
    /// <returns>
    /// <see langword="null"/> when <typeparamref name="TEntity"/> and <typeparamref name="TViewModel"/> are the same type, or when the configuration has no map between them.
    /// Otherwise the dictionary, including custom map expressions and resolvers that implement <see cref="IKendoGridExValueResolver{TEntity}"/>.
    /// The key is the view-model member name. <see cref="MapExpression{TEntity}.Path"/> is the entity path.
    /// </returns>
    public Dictionary<string, MapExpression<TEntity>> GetModelMappings<TEntity, TViewModel>(Dictionary<string, MapExpression<TEntity>> mappings = null)
    {
        if (SameTypes<TEntity, TViewModel>())
        {
            return null;
        }

        var map = _mapperConfiguration?.Internal().FindTypeMapFor<TEntity, TViewModel>();
        if (map == null)
        {
            return null;
        }

        mappings ??= [];

        // Custom expressions because they do not map field to field
        foreach (var propertyMap in map.PropertyMaps.Where(pm => pm.CustomMapExpression != null))
        {
            // Get the linq expression body
            string body = propertyMap.CustomMapExpression.Body.ToString();

            // Get the item tag
            string tag = propertyMap.CustomMapExpression.Parameters[0].Name;

            string destination = body.Replace($"{tag}.", string.Empty);
            string source = propertyMap.DestinationMember.Name;

            var customExpression = new MapExpression<TEntity>
            {
                Path = destination,
                Expression = propertyMap.CustomMapExpression.ToTypedExpression<TEntity>()
            };

            if (!mappings.ContainsKey(source))
            {
                mappings.Add(source, customExpression);
            }
        }

        foreach (var propertyMap in map.PropertyMaps.Where(pm => pm.CustomMapExpression is null and null))
        {
            var customResolver = propertyMap.Resolver;
            if (customResolver is IKendoGridExValueResolver<TEntity>)
            {
                string source = propertyMap.DestinationMember.Name;

                var kendoResolver = (IKendoGridExValueResolver<TEntity>)customResolver;
                string destination = kendoResolver.DestinationProperty;
                var expression = propertyMap.CustomMapExpression != null
                    ? propertyMap.CustomMapExpression.ToTypedExpression<TEntity>()
                    : kendoResolver.Expression;

                var customExpression = new MapExpression<TEntity>
                {
                    Path = destination,
                    Expression = expression
                };

                if (!mappings.ContainsKey(source))
                {
                    mappings.Add(source, customExpression);
                }
            }
        }

        return mappings;
    }

    /// <summary>
    /// Determines whether the entity and view-model types are the same type.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TViewModel">The view-model type.</typeparam>
    /// <returns><see langword="true"/> when <typeparamref name="TEntity"/> and <typeparamref name="TViewModel"/> are the same type; otherwise, <see langword="false"/>.</returns>
    public static bool SameTypes<TEntity, TViewModel>() => typeof(TEntity) == typeof(TViewModel);
}