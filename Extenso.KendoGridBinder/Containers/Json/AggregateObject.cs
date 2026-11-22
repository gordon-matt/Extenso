using System.Runtime.Serialization;

namespace Extenso.KendoGridBinder.Containers.Json;

/// <summary>
/// The JSON shape of one Kendo UI grid aggregate, such as count or sum of a field.
/// </summary>
[DataContract(Name = "aggregate")]
public class AggregateObject
{
    /// <summary>
    /// Gets or sets the field name the aggregate is calculated for. The name is also used in the dynamic LINQ alias.
    /// </summary>
    [DataMember(Name = "field")]
    public string Field { get; set; }

    /// <summary>
    /// Gets or sets the aggregate function name: count, sum, min, max, or average.
    /// </summary>
    [DataMember(Name = "aggregate")]
    public string Aggregate { get; set; }

    // TODO : is this used/supported ?
    /// <summary>
    /// Gets or sets the direction stored with the aggregate, from the JSON member dir. <see cref="GetLinqAggregate"/> does not read it.
    /// </summary>
    [DataMember(Name = "dir")]
    public string Direction { get; set; }

    /// <summary>
    /// Initializes an aggregate whose <see cref="Direction"/> is asc.
    /// </summary>
    public AggregateObject()
    {
        Direction = "asc";
    }

    /// <summary>
    /// Builds the dynamic LINQ aggregate selector for this field.
    /// </summary>
    /// <param name="fieldConverter">
    /// Optional conversion from the view-model field name to the entity path used inside the aggregate.
    /// When <see langword="null"/>, <see cref="Field"/> is used as the path. Count ignores the converted path.
    /// </param>
    /// <returns>
    /// For count, Count() aliased as count__ followed by <see cref="Field"/>.
    /// For sum, min, max, and average, that function over the TEntity__ alias and the converted path, aliased as the function name, two underscores, and <see cref="Field"/>.
    /// An empty string when <see cref="Aggregate"/> is any other value.
    /// </returns>
    /// <remarks>The function name match is case-sensitive.</remarks>
    public string GetLinqAggregate(Func<string, string> fieldConverter = null)
    {
        string convertedField = fieldConverter != null ? fieldConverter.Invoke(Field) : Field;
        return Aggregate switch
        {
            "count" => $"Count() as count__{Field}",
            "sum" => $"Sum(TEntity__.{convertedField}) as sum__{Field}",
            "max" => $"Max(TEntity__.{convertedField}) as max__{Field}",
            "min" => $"Min(TEntity__.{convertedField}) as min__{Field}",
            "average" => $"Average(TEntity__.{convertedField}) as average__{Field}",
            _ => string.Empty,
        };
    }
}