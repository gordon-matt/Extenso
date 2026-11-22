using System.Runtime.Serialization;

namespace Extenso.Data.Entity;

/// <summary>
/// An <see cref="IEntity"/> whose primary key is the single value <see cref="Id"/>.
/// </summary>
/// <typeparam name="T">The type of <see cref="Id"/>.</typeparam>
public abstract class BaseEntity<T> : IEntity
{
    /// <summary>
    /// Gets or sets the primary key.
    /// </summary>
    public T Id { get; set; }

    #region IEntity Members

    /// <summary>
    /// Gets the primary key as a one-element array containing <see cref="Id"/>.
    /// </summary>
    [IgnoreDataMember] // OData v8 does not like this property and will break if we don't use [IgnoreDataMember] here.
    public object[] KeyValues => [Id];

    #endregion IEntity Members
}
