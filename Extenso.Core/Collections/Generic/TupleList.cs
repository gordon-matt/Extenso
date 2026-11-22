namespace Extenso.Collections.Generic;

/// <summary>
/// Represents a <see cref="List{T}"/> of <see cref="Tuple{T1, T2}"/> values; a list of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
[Obsolete("Use a List<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleList<T1, T2> : List<Tuple<T1, T2>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the list.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    public void Add(T1 item1, T2 item2) => this.Add(new Tuple<T1, T2>(item1, item2));
}

/// <summary>
/// Represents a <see cref="List{T}"/> of <see cref="Tuple{T1, T2, T3}"/> values; a list of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
[Obsolete("Use a List<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleList<T1, T2, T3> : List<Tuple<T1, T2, T3>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the list.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3) => this.Add(new Tuple<T1, T2, T3>(item1, item2, item3));
}

/// <summary>
/// Represents a <see cref="List{T}"/> of <see cref="Tuple{T1, T2, T3, T4}"/> values; a list of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
[Obsolete("Use a List<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleList<T1, T2, T3, T4> : List<Tuple<T1, T2, T3, T4>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the list.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4) => this.Add(new Tuple<T1, T2, T3, T4>(item1, item2, item3, item4));
}

/// <summary>
/// Represents a <see cref="List{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5}"/> values; a list of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
[Obsolete("Use a List<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleList<T1, T2, T3, T4, T5> : List<Tuple<T1, T2, T3, T4, T5>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the list.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    /// <param name="item5">The fifth component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5) => this.Add(new Tuple<T1, T2, T3, T4, T5>(item1, item2, item3, item4, item5));
}

/// <summary>
/// Represents a <see cref="List{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5, T6}"/> values; a list of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
/// <typeparam name="T6">The type of the tuple's sixth component.</typeparam>
[Obsolete("Use a List<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleList<T1, T2, T3, T4, T5, T6> : List<Tuple<T1, T2, T3, T4, T5, T6>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the list.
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
/// Represents a <see cref="List{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5, T6, T7}"/> values; a list of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
/// <typeparam name="T6">The type of the tuple's sixth component.</typeparam>
/// <typeparam name="T7">The type of the tuple's seventh component.</typeparam>
[Obsolete("Use a List<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleList<T1, T2, T3, T4, T5, T6, T7> : List<Tuple<T1, T2, T3, T4, T5, T6, T7>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the list.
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
/// Represents a <see cref="List{T}"/> of <see cref="Tuple{T1, T2, T3, T4, T5, T6, T7, TRest}"/> values; a list of tuples with the given arity.
/// </summary>
/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
/// <typeparam name="T5">The type of the tuple's fifth component.</typeparam>
/// <typeparam name="T6">The type of the tuple's sixth component.</typeparam>
/// <typeparam name="T7">The type of the tuple's seventh component.</typeparam>
/// <typeparam name="TRest">Any generic Tuple object that defines the types of the tuple's remaining components.</typeparam>
[Obsolete("Use a List<T> of tuple types instead (see: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)")]
public class TupleList<T1, T2, T3, T4, T5, T6, T7, TRest> : List<Tuple<T1, T2, T3, T4, T5, T6, T7, TRest>>
{
    /// <summary>
    /// Adds a tuple built from the supplied components to the list.
    /// </summary>
    /// <param name="item1">The first component of the tuple.</param>
    /// <param name="item2">The second component of the tuple.</param>
    /// <param name="item3">The third component of the tuple.</param>
    /// <param name="item4">The fourth component of the tuple.</param>
    /// <param name="item5">The fifth component of the tuple.</param>
    /// <param name="item6">The sixth component of the tuple.</param>
    /// <param name="item7">The seventh component of the tuple.</param>
    /// <param name="item8">The eighth component of the tuple.</param>
    public void Add(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest item8) => this.Add(new Tuple<T1, T2, T3, T4, T5, T6, T7, TRest>(item1, item2, item3, item4, item5, item6, item7, item8));
}