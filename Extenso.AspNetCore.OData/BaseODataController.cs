using Extenso.Data.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.EntityFrameworkCore;

namespace Extenso.AspNetCore.OData;

/// <summary>
/// Provides HTTP CRUD operations for an OData entity set whose entities derive from <see cref="BaseEntity{TKey}"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type exposed by the controller. Must derive from <see cref="BaseEntity{TKey}"/>.</typeparam>
/// <typeparam name="TKey">The type of <see cref="BaseEntity{TKey}.Id"/>.</typeparam>
/// <remarks>
/// <see cref="Get(TKey, CancellationToken)"/> returns a <see cref="SingleResult{TEntity}"/> so OData query options such as <c>$expand</c> can be applied.
/// <see cref="GenericODataController{TEntity, TKey}.Get(TKey, CancellationToken)"/> returns the loaded entity directly, so those options are not applied.
/// <see cref="GetId"/> returns <see cref="BaseEntity{TKey}.Id"/>. Derived types must still implement <see cref="GenericODataController{TEntity, TKey}.SetNewId"/>.
/// Insert, update, patch, delete, and collection query actions are inherited from <see cref="GenericODataController{TEntity, TKey}"/>.
/// </remarks>
public abstract class BaseODataController<TEntity, TKey> : GenericODataController<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BaseODataController{TEntity, TKey}"/> class.
    /// </summary>
    /// <param name="authorizationService">The service that evaluates read and write policies.</param>
    /// <param name="repository">The repository that reads and writes <typeparamref name="TEntity"/> instances.</param>
    protected BaseODataController(IAuthorizationService authorizationService, IRepository<TEntity> repository)
        : base(authorizationService, repository)
    {
    }

    /// <summary>
    /// Gets the entity whose primary key is <paramref name="key"/> as a query that supports OData options such as <c>$expand</c>.
    /// </summary>
    /// <param name="key">The primary key from the OData URI. It is compared with <see cref="BaseEntity{TKey}.Id"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>
    /// An <see cref="OkObjectResult"/> (HTTP 200) that contains a <see cref="SingleResult{TEntity}"/> when the entity exists and <see cref="GenericODataController{TEntity, TKey}.CanViewEntityAsync"/> returns <see langword="true"/>;
    /// a <see cref="NotFoundResult"/> (HTTP 404) when no entity has <paramref name="key"/> after <see cref="GenericODataController{TEntity, TKey}.ApplyMandatoryFilterAsync"/>;
    /// or an <see cref="UnauthorizedResult"/> (HTTP 401) when the entity exists but cannot be viewed.
    /// </returns>
    /// <remarks>Responds to HTTP GET and is decorated with <see cref="EnableQueryAttribute"/>.</remarks>
    [EnableQuery]
    public override async Task<IActionResult> Get([FromODataUri] TKey key, CancellationToken cancellationToken)
    {
        var connection = GetDisposableConnection();
        var query = connection.Query(x => x.Id.Equals(key));
        query = await ApplyMandatoryFilterAsync(query, cancellationToken);
        var result = SingleResult.Create(query);

        var entity = await result.Queryable.FirstOrDefaultAsync(cancellationToken);
        return entity == null ? NotFound() : !await CanViewEntityAsync(entity) ? Unauthorized() : Ok(result);
    }

    /// <summary>
    /// Gets the primary key by reading <see cref="BaseEntity{TKey}.Id"/>.
    /// </summary>
    /// <param name="entity">The entity whose primary key is required.</param>
    /// <returns>The value of <see cref="BaseEntity{TKey}.Id"/> on <paramref name="entity"/>.</returns>
    protected override TKey GetId(TEntity entity) => entity.Id;
}