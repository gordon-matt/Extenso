using System.Linq.Expressions;

namespace Extenso.KendoGridBinder;

/// <summary>
/// An AutoMapper value resolver that also tells the grid which entity member to use when filtering or sorting the resolved view-model member.
/// </summary>
/// <typeparam name="TEntity">The entity type the resolver reads.</typeparam>
public interface IKendoGridExValueResolver<TEntity>
{
    /// <summary>
    /// Gets the expression that reads the resolved value from an entity.
    /// </summary>
    Expression<Func<TEntity, object>> Expression { get; }

    /// <summary>
    /// Gets the entity member path substituted into dynamic LINQ when the grid filters or sorts by the resolved view-model member.
    /// </summary>
    string DestinationProperty { get; }
}