namespace Extenso.Collections.Generic;

/// <summary>
/// Represents a <see cref="HashSet{T}"/> of <see cref="Tuple{T1, T2}"/> values; a set of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
[Obsolete("Use a HashSet<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleHashSet<T1, T2> : HashSet<Tuple<T1, T2>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the set.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    public void Add(T1 item1, T2 item2) => this.Add(new Tuple<T1, T2>(item1, item2));
}

/// <summary>
/// Represents a <see cref="HashSet{T}"/> of <see cref="Tuple{T1, T2, T3}"/> values; a set of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
[Obsolete("Use a HashSet<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleHashSet<T1, T2, T3> : HashSet<Tuple<T1, T2, T3>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the set.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3) => this.Add(new Tuple<T1, T2, T3>(item1, item2, item3));
}

/// <summary>
/// Represents a <see cref="HashSet{T}"/> of <see cref="Tuple{T1, T2, T3, T4}"/> values; a set of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
[Obsolete("Use a HashSet<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleHashSet<T1, T2, T3, T4> : HashSet<Tuple<T1, T2, T3, T4>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the set.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4) => this.Add(new Tuple<T1, T2, T3, T4>(item1, item2, item3, item4));
}

/// <summary>
/// Represents a <see cref="HashSet{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5}"/> values; a set of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
[Obsolete("Use a HashSet<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleHashSet<T1, T2, T3, T4, T5> : HashSet<Tuple<T1, T2, T3, T4, T5>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the set.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    /// <param name="item5">The fifth component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5) => this.Add(new Tuple<T1, T2, T3, T4, T5>(item1, item2, item3, item4, item5));
}

/// <summary>
/// Represents a <see cref="HashSet{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5, T6}"/> values; a set of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
/// <typeparam name="T6">The type of the tuple's sixth component.</typeparam>
[Obsolete("Use a HashSet<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleHashSet<T1, T2, T3, T4, T5, T6> : HashSet<Tuple<T1, T2, T3, T4, T5, T6>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the set.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    /// <param name="item5">The fifth component of the tuple.</param>
    /// <param name="item6">The sixth component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6) => this.Add(new Tuple<T1, T2, T3, T4, T5, T6>(item1, item2, item3, item4, item5, item6));
}

/// <summary>
/// Represents a <see cref="HashSet{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5, T6, T7}"/> values; a set of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
/// <typeparam name="T6">The type of the tuple's sixth component.</typeparam>
/// <typeparam name="T7">The type of the tuple's seventh component.</typeparam>
[Obsolete("Use a HashSet<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleHashSet<T1, T2, T3, T4, T5, T6, T7> : HashSet<Tuple<T1, T2, T3, T4, T5, T6, T7>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the set.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    /// <param name="item5">The fifth component of the tuple.</param>
    /// <param name="item6">The sixth component of the tuple.</param>
    /// <param name="item7">The seventh component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7) => this.Add(new Tuple<T1, T2, T3, T4, T5, T6, T7>(item1, item2, item3, item4, item5, item6, item7));
}

/// <summary>
/// Represents a <see cref="HashSet{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5, T6, T7, T8}"/> values; a set of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
/// <typeparam name="T6">The type of the tuple's sixth component.</typeparam>
/// <typeparam name="T7">The type of the tuple's seventh component.</typeparam>
/// <typeparam name="T8">The type of the tuple's eighth component.</typeparam>
[Obsolete("Use a HashSet<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleHashSet<T1, T2, T3, T4, T5, T6, T7, T8> : HashSet<Tuple<T1, T2, T3, T4, T5, T6, T7, T8>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the set.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    /// <param name="item5">The fifth component of the tuple.</param>
    /// <param name="item6">The sixth component of the tuple.</param>
    /// <param name="item7">The seventh component of the tuple.</param>
    /// <param name="item8">The eighth component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, T8 item8) => this.Add(new Tuple<T1, T2, T3, T4, T5, T6, T7, T8>(item1, item2, item3, item4, item5, item6, item7, item8));
}