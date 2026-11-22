namespace Extenso.Mapping;

/// <summary>
/// Identifies a registered object map by its source <see cref="Type"/> and destination <see cref="Type"/>.
/// </summary>
public readonly struct TypePair : IEquatable<TypePair>
{
    /// <summary>
    /// Gets the type being mapped from.
    /// </summary>
    public Type Source { get; }

    /// <summary>
    /// Gets the type being mapped to.
    /// </summary>
    public Type Destination { get; }

    /// <summary>
    /// Initializes a pair from the source and destination types.
    /// </summary>
    /// <param name="source">The type being mapped from.</param>
    /// <param name="destination">The type being mapped to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="destination"/> is <see langword="null"/>.</exception>
    public TypePair(Type source, Type destination)
    {
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Destination = destination ?? throw new ArgumentNullException(nameof(destination));
    }

    /// <summary>
    /// Determines whether this pair refers to the same source and destination types as another pair.
    /// </summary>
    /// <param name="other">The pair to compare with this instance.</param>
    /// <returns><see langword="true"/> when both pairs have the same <see cref="Source"/> and the same <see cref="Destination"/>; otherwise, <see langword="false"/>.</returns>
    public bool Equals(TypePair other) =>
        Source == other.Source && Destination == other.Destination;

    /// <summary>
    /// Returns a hash code based on <see cref="Source"/> and <see cref="Destination"/>.
    /// </summary>
    /// <returns>A hash code for this pair.</returns>
    public override int GetHashCode() =>
        HashCode.Combine(Source, Destination);
}