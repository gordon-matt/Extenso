namespace Extenso.Data.Entity;

/// <summary>
/// An entity that exposes the key values repositories use to match a tracked instance.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Gets the primary key values for this entity.
    /// </summary>
    /// <remarks>When a detached entity is saved, repositories compare these values with entities already tracked by the context.</remarks>
    [Newtonsoft.Json.JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    object[] KeyValues { get; }
}
