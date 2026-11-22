namespace Extenso.Mapping;

/// <summary>
/// Provides extension methods that apply a map registered with <see cref="ExtensoMapper"/>.
/// </summary>
public static class Extensions
{
    //extension<TSource>(TSource source)
    //{
    //    public TDest MapTo<TDest>() => ExtensoMapper.Map<TSource, TDest>(source);
    //}

    extension(object source)
    {
        /// <summary>
        /// Maps this object to <typeparamref name="TDest"/> using the function registered for its runtime type.
        /// </summary>
        /// <typeparam name="TDest">The destination type.</typeparam>
        /// <returns>The mapped <typeparamref name="TDest"/> instance.</returns>
        /// <exception cref="ArgumentNullException">The object is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No mapping is registered from the runtime type to <typeparamref name="TDest"/>.</exception>
        public TDest MapTo<TDest>() => source is null
            ? throw new ArgumentNullException(nameof(source))
            : (TDest)ExtensoMapper.Map(source, source.GetType(), typeof(TDest));
    }
}