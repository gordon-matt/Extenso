using System.Linq.Expressions;

namespace Extenso.KendoGridBinder.AutoMapperExtensions;

/// <summary>
/// Maps one view-model field name to the entity member the grid should filter, sort, or group by.
/// </summary>
/// <typeparam name="TEntity">The entity type the expression reads.</typeparam>
public class MapExpression<TEntity>
{
    /// <summary>
    /// Gets or sets the entity member path inserted into dynamic LINQ, such as Company.Name.
    /// </summary>
    public string Path { get; set; }

    /// <summary>
    /// Gets or sets the expression that reads the mapped value from an entity.
    /// </summary>
    public Expression<Func<TEntity, object>> Expression { get; set; }
}