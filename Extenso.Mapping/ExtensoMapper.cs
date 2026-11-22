using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using Extenso.Reflection;
using Microsoft.EntityFrameworkCore.Query;

namespace Extenso.Mapping;

/// <summary>
/// Registers and applies object-to-object maps.
/// Call <see cref="Register{TSource, TDestination}(Func{TSource, TDestination})"/> to store a mapping function, then <see cref="Map{TSource, TDestination}(TSource)"/> to apply it.
/// Other methods rewrite query expressions from the source type to the destination type.
/// </summary>
public static class ExtensoMapper
{
    private static readonly ConcurrentDictionary<TypePair, Lazy<Delegate>> expressionMappingCache = new();
    private static readonly ConcurrentDictionary<TypePair, Func<object, object>> mappings = new();

    /// <summary>
    /// Registers the function used to map <typeparamref name="TSource"/> to <typeparamref name="TDestination"/>.
    /// </summary>
    /// <typeparam name="TSource">The type being mapped from.</typeparam>
    /// <typeparam name="TDestination">The type being mapped to.</typeparam>
    /// <param name="mapFunc">The function that creates a <typeparamref name="TDestination"/> from a <typeparamref name="TSource"/>. A later registration for the same pair replaces this one.</param>
    public static void Register<TSource, TDestination>(Func<TSource, TDestination> mapFunc)
    {
        var key = new TypePair(typeof(TSource), typeof(TDestination));
        mappings[key] = source => mapFunc((TSource)source);
    }

    /// <summary>
    /// Maps <paramref name="source"/> to <typeparamref name="TDestination"/> with the function registered for this pair.
    /// </summary>
    /// <typeparam name="TSource">The type being mapped from.</typeparam>
    /// <typeparam name="TDestination">The type being mapped to.</typeparam>
    /// <param name="source">The object to map.</param>
    /// <returns>The <typeparamref name="TDestination"/> produced by the registered function.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">No mapping from <typeparamref name="TSource"/> to <typeparamref name="TDestination"/> has been registered.</exception>
    public static TDestination Map<TSource, TDestination>(TSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var key = new TypePair(typeof(TSource), typeof(TDestination));

        return mappings.TryGetValue(key, out var mapFunc)
            ? (TDestination)mapFunc(source)
            : throw new InvalidOperationException($"Mapping from {typeof(TSource)} to {typeof(TDestination)} is not registered.");
    }

    /// <summary>
    /// Maps <paramref name="source"/> with the function registered for <paramref name="sourceType"/> and <paramref name="destinationType"/>.
    /// </summary>
    /// <param name="source">The object to map. The registered function casts it to <paramref name="sourceType"/>.</param>
    /// <param name="sourceType">The source type the mapping was registered under. This is not taken from the runtime type of <paramref name="source"/>.</param>
    /// <param name="destinationType">The destination type the mapping was registered under.</param>
    /// <returns>The object produced by the registered function.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/>, <paramref name="sourceType"/>, or <paramref name="destinationType"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">No mapping from <paramref name="sourceType"/> to <paramref name="destinationType"/> has been registered.</exception>
    /// <exception cref="InvalidCastException"><paramref name="source"/> is not an instance of <paramref name="sourceType"/>.</exception>
    public static object Map(object source, Type sourceType, Type destinationType)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(sourceType);
        ArgumentNullException.ThrowIfNull(destinationType);

        var key = new TypePair(sourceType, destinationType);

        return mappings.TryGetValue(key, out var mapFunc)
            ? mapFunc(source)
            : throw new InvalidOperationException($"Mapping from {sourceType} to {destinationType} is not registered.");
    }

    /// <summary>
    /// Rewrites an include path so that it is evaluated against <typeparamref name="TDestination"/> instead of <typeparamref name="TSource"/>.
    /// </summary>
    /// <typeparam name="TSource">The type the original path is bound to.</typeparam>
    /// <typeparam name="TDestination">The type the rewritten path is bound to.</typeparam>
    /// <typeparam name="TProperty">The type of the included member.</typeparam>
    /// <param name="includePath">The member path to rewrite, such as the lambda passed to an Entity Framework include.</param>
    /// <returns>A lambda with the same body shape, parameterized by <typeparamref name="TDestination"/>.</returns>
    /// <remarks>Property names are matched without regard to case. A nested type is substituted when <see cref="Register{TSource, TDestination}(Func{TSource, TDestination})"/> has a map for that type.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="includePath"/> is <see langword="null"/>.</exception>
    public static Expression<Func<TDestination, TProperty>> MapInclude<TSource, TDestination, TProperty>(
        Expression<Func<TSource, TProperty>> includePath)
    {
        ArgumentNullException.ThrowIfNull(includePath);

        var parameter = Expression.Parameter(typeof(TDestination), "x");
        var visitor = new ExpressionMappingVisitor<TSource, TDestination>(parameter);
        var body = visitor.Visit(includePath.Body);

        return Expression.Lambda<Func<TDestination, TProperty>>(body, parameter);
    }

    /// <summary>
    /// Rewrites an include operator defined on <see cref="IQueryable{TSource}"/> so that it applies to <typeparamref name="TDestination"/>.
    /// </summary>
    /// <typeparam name="TSource">The element type of the original query.</typeparam>
    /// <typeparam name="TDestination">The element type of the rewritten query.</typeparam>
    /// <param name="includeExpression">An expression that accepts a query of <typeparamref name="TSource"/> and returns a query with the include applied.</param>
    /// <returns>A compiled function that applies the rewritten include to a query of <typeparamref name="TDestination"/>.</returns>
    /// <remarks>Every occurrence of <typeparamref name="TSource"/> in the expression is replaced with <typeparamref name="TDestination"/>. Member lookup during that replacement is case-sensitive.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="includeExpression"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A member or constructor on <typeparamref name="TSource"/> has no match on <typeparamref name="TDestination"/>.</exception>
    public static Func<IQueryable<TDestination>, IQueryable<TDestination>> MapInclude<TSource, TDestination>(
        Expression<Func<IQueryable<TSource>, IQueryable<TSource>>> includeExpression) => MapQuery<TSource, TDestination>(includeExpression);

    /// <summary>
    /// Rewrites an ordering operator defined on <see cref="IQueryable{TSource}"/> so that it applies to <typeparamref name="TDestination"/>.
    /// </summary>
    /// <typeparam name="TSource">The element type of the original query.</typeparam>
    /// <typeparam name="TDestination">The element type of the rewritten query.</typeparam>
    /// <param name="orderByExpression">An expression that accepts a query of <typeparamref name="TSource"/> and returns the ordered query.</param>
    /// <returns>A compiled function that applies the rewritten ordering to a query of <typeparamref name="TDestination"/>.</returns>
    /// <remarks>Every occurrence of <typeparamref name="TSource"/> in the expression is replaced with <typeparamref name="TDestination"/>. Member lookup during that replacement is case-sensitive.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="orderByExpression"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A member or constructor on <typeparamref name="TSource"/> has no match on <typeparamref name="TDestination"/>.</exception>
    public static Func<IQueryable<TDestination>, IQueryable<TDestination>> MapOrderBy<TSource, TDestination>(
        Expression<Func<IQueryable<TSource>, IQueryable<TSource>>> orderByExpression) => MapQuery<TSource, TDestination>(orderByExpression);

    /// <summary>
    /// Rewrites a predicate so that it is evaluated against <typeparamref name="TDestination"/> instead of <typeparamref name="TSource"/>.
    /// </summary>
    /// <typeparam name="TSource">The type the original predicate is bound to.</typeparam>
    /// <typeparam name="TDestination">The type the rewritten predicate is bound to.</typeparam>
    /// <param name="predicate">The predicate to rewrite, such as the lambda passed to a where clause.</param>
    /// <returns>A predicate with the same body shape, parameterized by <typeparamref name="TDestination"/>.</returns>
    /// <remarks>
    /// The rewriter for a type pair is cached. Property names are matched without regard to case.
    /// A nested type is substituted when <see cref="Register{TSource, TDestination}(Func{TSource, TDestination})"/> has a map for that type.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="predicate"/> is <see langword="null"/>.</exception>
    public static Expression<Func<TDestination, bool>> MapPredicate<TSource, TDestination>(
        Expression<Func<TSource, bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var key = new TypePair(typeof(TSource), typeof(TDestination));

        var lazyDelegate = expressionMappingCache.GetOrAdd(key, k =>
            new Lazy<Delegate>(() => CompileExpressionMapping<TSource, TDestination>()));

        var compiledFunc = (Func<Expression<Func<TSource, bool>>, Expression<Func<TDestination, bool>>>)lazyDelegate.Value;
        return compiledFunc(predicate);
    }

    /// <summary>
    /// Rewrites a projection so that it reads <typeparamref name="TDestination"/> instead of <typeparamref name="TSource"/>.
    /// </summary>
    /// <typeparam name="TSource">The type the original projection is bound to.</typeparam>
    /// <typeparam name="TDestination">The type the rewritten projection is bound to.</typeparam>
    /// <typeparam name="TResult">The type produced by the projection.</typeparam>
    /// <param name="projectionExpression">The projection to rewrite.</param>
    /// <returns>The projection with <typeparamref name="TSource"/> replaced by <typeparamref name="TDestination"/>.</returns>
    /// <remarks>Replacement is structural. It does not call the function stored by <see cref="Register{TSource, TDestination}(Func{TSource, TDestination})"/>. Member lookup is case-sensitive.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="projectionExpression"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A member or constructor on <typeparamref name="TSource"/> has no match on <typeparamref name="TDestination"/>.</exception>
    public static Expression<Func<TDestination, TResult>> MapProjection<TSource, TDestination, TResult>(
        Expression<Func<TSource, TResult>> projectionExpression)
    {
        ArgumentNullException.ThrowIfNull(projectionExpression);
        var mapping = new Dictionary<Type, Type> { { typeof(TSource), typeof(TDestination) } };
        var newProjection = (LambdaExpression)ExpressionTypeMapper.ReplaceTypes(projectionExpression, mapping);
        return (Expression<Func<TDestination, TResult>>)newProjection;
    }

    /// <summary>
    /// Projects each element of <paramref name="query"/> into a new <typeparamref name="TDestination"/> by copying same-named properties.
    /// </summary>
    /// <typeparam name="TSource">The element type of <paramref name="query"/>.</typeparam>
    /// <typeparam name="TDestination">The element type of the projected query.</typeparam>
    /// <param name="query">The query to project.</param>
    /// <returns>A query that constructs a <typeparamref name="TDestination"/> for each source element.</returns>
    /// <remarks>
    /// Writable destination properties are bound when <typeparamref name="TSource"/> has a property of the same name. The match is case-sensitive.
    /// Nested reference types other than <see cref="string"/>, and generic collections of such types, are projected the same way.
    /// A value is converted when the property types differ. This projection does not call the function stored by <see cref="Register{TSource, TDestination}(Func{TSource, TDestination})"/>.
    /// <typeparamref name="TDestination"/> and each nested destination type need a parameterless constructor.
    /// </remarks>
    /// <exception cref="InvalidOperationException">A destination property cannot be bound from the matching source property.</exception>
    public static IQueryable<TDestination> MapQuery<TSource, TDestination>(this IQueryable<TSource> query)
    {
        // Create the parameter expression for the source type
        var parameter = Expression.Parameter(typeof(TSource), "src");

        // Build the mapping expression
        var body = CreateMappingExpression<TSource, TDestination>(parameter);

        // Create the final selector lambda
        var selector = Expression.Lambda<Func<TSource, TDestination>>(body, parameter);

        // Apply the mapping to the query
        return query.Select(selector);
    }

    /// <summary>
    /// Rewrites an update expression so that it constructs and reads <typeparamref name="TDestination"/> instead of <typeparamref name="TSource"/>.
    /// </summary>
    /// <typeparam name="TSource">The type used by <paramref name="updateFactory"/>.</typeparam>
    /// <typeparam name="TDestination">The type used by the rewritten expression.</typeparam>
    /// <param name="updateFactory">The update expression to rewrite.</param>
    /// <returns>The update expression with <typeparamref name="TSource"/> replaced by <typeparamref name="TDestination"/>.</returns>
    /// <remarks>Replacement is structural. It does not call the function stored by <see cref="Register{TSource, TDestination}(Func{TSource, TDestination})"/>. Member lookup is case-sensitive.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="updateFactory"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A member or constructor on <typeparamref name="TSource"/> has no match on <typeparamref name="TDestination"/>.</exception>
    public static Expression<Func<TDestination, TDestination>> MapUpdate<TSource, TDestination>(
        Expression<Func<TSource, TSource>> updateFactory)
    {
        ArgumentNullException.ThrowIfNull(updateFactory);
        var mapping = new Dictionary<Type, Type> { { typeof(TSource), typeof(TDestination) } };
        var newUpdate = (LambdaExpression)ExpressionTypeMapper.ReplaceTypes(updateFactory, mapping);
        return (Expression<Func<TDestination, TDestination>>)newUpdate;
    }

    /// <summary>
    /// Rewrites an <see cref="UpdateSettersBuilder{TSource}"/> expression so that it sets properties on <typeparamref name="TDestination"/>.
    /// </summary>
    /// <typeparam name="TSource">The entity type the original setters update.</typeparam>
    /// <typeparam name="TDestination">The entity type the rewritten setters update.</typeparam>
    /// <param name="setPropertyCalls">The setter expression passed to an Entity Framework update, written against <typeparamref name="TSource"/>.</param>
    /// <returns>The setter expression with <typeparamref name="TSource"/> replaced by <typeparamref name="TDestination"/>.</returns>
    /// <remarks>
    /// Both <typeparamref name="TSource"/> and <see cref="UpdateSettersBuilder{TSource}"/> are replaced.
    /// Member lookup is case-sensitive. The function stored by <see cref="Register{TSource, TDestination}(Func{TSource, TDestination})"/> is not called.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="setPropertyCalls"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A member or constructor on <typeparamref name="TSource"/> has no match on <typeparamref name="TDestination"/>.</exception>
    public static Expression<Action<UpdateSettersBuilder<TDestination>>> MapSetPropertyCalls<TSource, TDestination>(
        Expression<Action<UpdateSettersBuilder<TSource>>> setPropertyCalls)
    {
        ArgumentNullException.ThrowIfNull(setPropertyCalls);
        var mapping = new Dictionary<Type, Type>
        {
            { typeof(TSource), typeof(TDestination) },
            { typeof(UpdateSettersBuilder<TSource>), typeof(UpdateSettersBuilder<TDestination>) }
        };
        var newSetPropertyCalls = (LambdaExpression)ExpressionTypeMapper.ReplaceTypes(setPropertyCalls, mapping);
        return (Expression<Action<UpdateSettersBuilder<TDestination>>>)newSetPropertyCalls;
    }

    #region Private Methods

    private static Func<Expression<Func<TSource, bool>>, Expression<Func<TDestination, bool>>> CompileExpressionMapping<TSource, TDestination>() =>
        predicate =>
        {
            var parameter = Expression.Parameter(typeof(TDestination), "x");
            var visitor = new ExpressionMappingVisitor<TSource, TDestination>(parameter);
            var body = visitor.Visit(predicate.Body);
            return Expression.Lambda<Func<TDestination, bool>>(body, parameter);
        };

    private static Expression CreateMappingExpression<TSource, TDestination>(ParameterExpression parameter)
    {
        var bindings = new List<MemberBinding>();
        var destinationType = typeof(TDestination);

        foreach (var destProp in destinationType.GetProperties().Where(p => p.CanWrite))
        {
            try
            {
                var sourceProp = typeof(TSource).GetProperty(destProp.Name);
                if (sourceProp == null) continue;

                var sourceExpr = Expression.Property(parameter, sourceProp);
                Expression mappedExpr;

                // Handle nested object mapping
                if (RequiresNestedMapping(sourceProp.PropertyType, destProp.PropertyType))
                {
                    mappedExpr = CreateNestedMappingExpression(sourceExpr, sourceProp.PropertyType, destProp.PropertyType);
                }
                else
                {
                    // Simple property mapping
                    mappedExpr = sourceExpr;

                    // Add conversion if needed
                    if (sourceProp.PropertyType != destProp.PropertyType)
                    {
                        mappedExpr = Expression.Convert(mappedExpr, destProp.PropertyType);
                    }
                }

                bindings.Add(Expression.Bind(destProp, mappedExpr));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to map property {destProp.Name} from {typeof(TSource)} to {typeof(TDestination)}", ex);
            }
        }

        return Expression.MemberInit(Expression.New(destinationType), bindings);
    }

    private static Expression CreateMappingExpression(ParameterExpression parameter, Type sourceType, Type destType)
    {
        var bindings = new List<MemberBinding>();

        foreach (var destProp in destType.GetProperties().Where(p => p.CanWrite))
        {
            var sourceProp = sourceType.GetProperty(destProp.Name);
            if (sourceProp == null) continue;

            var sourceExpr = Expression.Property(parameter, sourceProp);
            Expression mappedExpr;

            if (RequiresNestedMapping(sourceProp.PropertyType, destProp.PropertyType))
            {
                mappedExpr = CreateNestedMappingExpression(sourceExpr, sourceProp.PropertyType, destProp.PropertyType);
            }
            else
            {
                mappedExpr = sourceExpr;
                if (sourceProp.PropertyType != destProp.PropertyType)
                {
                    mappedExpr = Expression.Convert(mappedExpr, destProp.PropertyType);
                }
            }

            bindings.Add(Expression.Bind(destProp, mappedExpr));
        }

        return Expression.MemberInit(Expression.New(destType), bindings);
    }

    private static Expression CreateNestedMappingExpression(Expression sourceExpr, Type sourceType, Type destType)
    {
        // Handle collection types
        if (sourceType.IsCollection() && destType.IsCollection())
        {
            var sourceElementType = sourceType.GetGenericArguments()[0];
            var destElementType = destType.GetGenericArguments()[0];

            // Create the mapping expression for the elements
            var elementParam = Expression.Parameter(sourceElementType, "element");
            var elementMapping = CreateMappingExpression(elementParam, sourceElementType, destElementType);
            var elementLambda = Expression.Lambda(elementMapping, elementParam);

            // Call Select() to map each element
            var selectMethod = typeof(Enumerable).GetMethods()
                .First(m => m.Name == "Select" && m.GetParameters().Length == 2)
                .MakeGenericMethod(sourceElementType, destElementType);

            var selectCall = Expression.Call(selectMethod, sourceExpr, elementLambda);

            // Convert to destination collection type if needed
            if (destType.IsAssignableFrom(selectCall.Type))
            {
                return selectCall;
            }

            // Handle case where we need to convert to a specific collection type (like List<T>)
            var toListMethod = typeof(Enumerable).GetMethod("ToList")
                .MakeGenericMethod(destElementType);
            return Expression.Call(toListMethod, selectCall);
        }

        // Original handling for non-collection types
        var nestedParameter = Expression.Parameter(sourceType, "nested");
        var nestedBody = CreateMappingExpression(nestedParameter, sourceType, destType);
        var nestedLambda = Expression.Lambda(nestedBody, nestedParameter);
        return Expression.Invoke(nestedLambda, sourceExpr);
    }

    private static Func<IQueryable<TDestination>, IQueryable<TDestination>> MapQuery<TSource, TDestination>(
       Expression<Func<IQueryable<TSource>, IQueryable<TSource>>> queryExpression)
    {
        ArgumentNullException.ThrowIfNull(queryExpression);

        var mapping = new Dictionary<Type, Type> { { typeof(TSource), typeof(TDestination) } };
        var newInclude = (LambdaExpression)ExpressionTypeMapper.ReplaceTypes(queryExpression, mapping);

        var newBody = Expression.Convert(newInclude.Body, typeof(IQueryable<TDestination>));
        var lambda = Expression.Lambda<Func<IQueryable<TDestination>, IQueryable<TDestination>>>(newBody, newInclude.Parameters[0]);

        return lambda.Compile();
    }

    private static bool RequiresNestedMapping(Type sourceType, Type destType)
    {
        if (sourceType.IsCollection() && destType.IsCollection())
        {
            var sourceElementType = sourceType.GetGenericArguments()[0];
            var destElementType = destType.GetGenericArguments()[0];
            return RequiresNestedMapping(sourceElementType, destElementType);
        }

        return !sourceType.IsValueType &&
               !destType.IsValueType &&
               sourceType != typeof(string) &&
               destType != typeof(string) &&
               sourceType != destType;
    }

    #endregion Private Methods

    #region Nested Types

    private class ExpressionMappingVisitor<TSource, TDestination> : ExpressionVisitor
    {
        private static readonly ConcurrentDictionary<MemberInfo, MemberInfo> memberMappingsCache = new();
        private static readonly ConcurrentDictionary<Type, Type> typeMappingsCache = new();
        private readonly ParameterExpression parameter;
        private readonly Dictionary<MemberExpression, MemberExpression> visitedMembers = [];

        public ExpressionMappingVisitor(ParameterExpression parameter)
        {
            this.parameter = parameter;
        }

        internal static Type GetMappedType(Type sourceType)
        {
            if (sourceType == null) return null;

            // Check cache first
            if (typeMappingsCache.TryGetValue(sourceType, out var cachedType))
            {
                return cachedType;
            }

            // Optimized lookup in mappings dictionary
            foreach (var mapping in mappings)
            {
                if (mapping.Key.Source == sourceType)
                {
                    typeMappingsCache[sourceType] = mapping.Key.Destination;
                    return mapping.Key.Destination;
                }
            }

            typeMappingsCache[sourceType] = null; // Cache negative results too
            return null;
        }

        protected override Expression VisitLambda<T>(Expression<T> node)
        {
            var parameters = node.Parameters.Select(p =>
                p.Type == typeof(TSource) ? parameter : p).ToArray();
            var body = Visit(node.Body);
            return Expression.Lambda(body, parameters);
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            // Check cache first
            if (visitedMembers.TryGetValue(node, out var cachedResult))
            {
                return cachedResult;
            }

            // Handle primitive types directly
            if (node.Member.DeclaringType?.IsPrimitive == true ||
                node.Member.DeclaringType == typeof(string) ||
                node.Member.DeclaringType == typeof(decimal))
            {
                return base.VisitMember(node);
            }

            var newExpression = Visit(node.Expression);
            var destMember = GetMappedMember(node.Member, newExpression?.Type) ?? node.Member;

            var result = Expression.MakeMemberAccess(newExpression, destMember);

            // Cache the result
            visitedMembers[node] = result;

            return result;
        }

        protected override Expression VisitMemberInit(MemberInitExpression node)
        {
            var newExpression = (NewExpression)Visit(node.NewExpression);

            var bindings = node.Bindings.Select(binding => binding is MemberAssignment assignment
                    ? Expression.Bind(
                        GetMappedMember(binding.Member) ?? binding.Member,
                        Visit(assignment.Expression)
                    )
                    : binding);

            return Expression.MemberInit(newExpression, bindings);
        }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            if (node.Method.DeclaringType == typeof(Queryable))
            {
                var args = node.Arguments.Select(arg =>
                {
                    if (arg is UnaryExpression unary && unary.Operand is LambdaExpression lambda)
                    {
                        var newParams = lambda.Parameters.Select(p =>
                            Expression.Parameter(
                                GetMappedType(p.Type) ?? p.Type,
                                p.Name));

                        var newBody = Visit(lambda.Body);
                        return Expression.Quote(
                            Expression.Lambda(newBody, newParams));
                    }
                    return Visit(arg);
                }).ToArray();

                var method = node.Method.GetGenericMethodDefinition();
                var genericArgs = node.Method.GetGenericArguments()
                    .Select(t => GetMappedType(t) ?? t)
                    .ToArray();

                var newMethod = method.MakeGenericMethod(genericArgs);
                return Expression.Call(null, newMethod, args);
            }

            return base.VisitMethodCall(node);
        }

        protected override Expression VisitNew(NewExpression node)
        {
            var mappedType = GetMappedType(node.Type) ?? node.Type;
            var args = node.Arguments.Select(Visit);

            return node.Members != null
                ? Expression.New(
                    GetMatchingConstructor(mappedType, node.Constructor),
                    args,
                    node.Members.Select(m => GetMappedMember(m) ?? m)
                )
                : Expression.New(
                GetMatchingConstructor(mappedType, node.Constructor),
                args
            );
        }

        protected override Expression VisitParameter(ParameterExpression node) =>
            node.Type == typeof(TSource) ? parameter : base.VisitParameter(node);

        private static MemberInfo GetMappedMember(MemberInfo sourceMember, Type currentDestType)
        {
            // First try exact match in current type
            var destMember = currentDestType?.GetProperty(sourceMember.Name,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (destMember != null) return destMember;

            // Check if declaring type is mapped
            var sourceDeclaringType = sourceMember.DeclaringType;
            if (sourceDeclaringType == null) return null;

            var mappedType = GetMappedType(sourceDeclaringType);
            return mappedType != null
                ? mappedType.GetProperty(sourceMember.Name,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                : (MemberInfo)null;
        }

        private static MemberInfo GetMappedMember(MemberInfo sourceMember) => sourceMember.DeclaringType.IsPrimitive ||
            sourceMember.DeclaringType == typeof(string) ||
            sourceMember.DeclaringType == typeof(decimal)
            ? sourceMember
            : memberMappingsCache.GetOrAdd(sourceMember, key =>
            {
                if (key is PropertyInfo sourceProp)
                {
                    // For projections, we want to keep the original property
                    if (sourceProp.DeclaringType != typeof(TSource) && sourceProp.DeclaringType != typeof(TDestination))
                    {
                        return sourceProp;
                    }

                    var destProp = typeof(TDestination).GetProperty(sourceProp.Name);
                    if (destProp != null) return destProp;

                    var sourceDeclaringType = sourceProp.DeclaringType;
                    var mappedType = GetMappedType(sourceDeclaringType);
                    if (mappedType != null)
                    {
                        return mappedType.GetProperty(sourceProp.Name) ?? sourceProp;
                    }
                }
                return sourceMember; // Return original if no mapping found
            });

        private static ConstructorInfo GetMatchingConstructor(Type type, ConstructorInfo sourceConstructor) => sourceConstructor == null
            ? null
            : type.GetConstructors()
            .FirstOrDefault(c =>
                c.GetParameters().Select(p => p.ParameterType)
                    .SequenceEqual(sourceConstructor.GetParameters()
                    .Select(p => GetMappedType(p.ParameterType) ?? p.ParameterType)));
    }

    #endregion Nested Types
}