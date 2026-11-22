using Extenso.Data.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace Extenso.AspNetCore.OData;

/// <summary>
/// Provides HTTP CRUD operations for an OData entity set of <typeparamref name="TEntity"/>.
/// Read and write access can be limited with <see cref="ReadPermission"/> and <see cref="WritePermission"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type exposed by the controller and stored by <see cref="Repository"/>.</typeparam>
/// <typeparam name="TKey">The type of the entity's primary key.</typeparam>
/// <remarks>
/// <see cref="AuthorizeAsync"/> treats a <see langword="null"/> or empty policy name as success.
/// <see cref="Get(TKey, CancellationToken)"/> returns the loaded entity, so OData query options such as <c>$expand</c> are not applied.
/// <see cref="BaseODataController{TEntity, TKey}"/> overrides that action for entities that derive from <see cref="BaseEntity{TKey}"/>.
/// </remarks>
public abstract class GenericODataController<TEntity, TKey> : ODataController, IDisposable
    where TEntity : class
{
    #region Non-Public Properties

    private IRepositoryConnection<TEntity> disposableConnection = null;

    /// <summary>
    /// Gets the repository that reads and writes <typeparamref name="TEntity"/> instances.
    /// </summary>
    protected IRepository<TEntity> Repository { get; private set; }

    /// <summary>
    /// Gets the OData query options that are excluded when <see cref="Get(ODataQueryOptions{TEntity}, CancellationToken)"/> composes a query.
    /// </summary>
    /// <remarks>The default value is <see cref="AllowedQueryOptions.None"/>, so every query option is applied.</remarks>
    protected virtual AllowedQueryOptions IgnoreQueryOptions => AllowedQueryOptions.None;

    /// <summary>
    /// Gets the authorization policy name required to read entities.
    /// </summary>
    /// <remarks>The default value is <see langword="null"/>. <see cref="AuthorizeAsync"/> treats a <see langword="null"/> or empty name as success.</remarks>
    protected virtual string ReadPermission => null;

    /// <summary>
    /// Gets the authorization policy name required to insert, update, or delete entities.
    /// </summary>
    /// <remarks>The default value is <see langword="null"/>. <see cref="AuthorizeAsync"/> treats a <see langword="null"/> or empty name as success.</remarks>
    protected virtual string WritePermission => null;

    #endregion Non-Public Properties

    /// <summary>
    /// Gets or sets the service that evaluates <see cref="ReadPermission"/> and <see cref="WritePermission"/>.
    /// </summary>
    protected IAuthorizationService AuthorizationService { get; set; }

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="GenericODataController{TEntity, TKey}"/> class.
    /// </summary>
    /// <param name="authorizationService">The service that evaluates read and write policies. Assigned to <see cref="AuthorizationService"/>.</param>
    /// <param name="repository">The repository that reads and writes <typeparamref name="TEntity"/> instances. Assigned to <see cref="Repository"/>.</param>
    public GenericODataController(IAuthorizationService authorizationService, IRepository<TEntity> repository)
    {
        AuthorizationService = authorizationService;
        Repository = repository;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Gets the entities in the set for an HTTP GET request, after <see cref="ApplyMandatoryFilterAsync"/> and the OData query options from the request are applied.
    /// </summary>
    /// <param name="options">The OData query options to apply, such as filter, order, and page size.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. Passed to <see cref="ApplyMandatoryFilterAsync"/>.</param>
    /// <returns>
    /// An <see cref="UnauthorizedResult"/> (HTTP 401) when <see cref="ReadPermission"/> is not satisfied;
    /// otherwise an <see cref="OkObjectResult"/> (HTTP 200) whose value is the result of applying <paramref name="options"/> to the filtered query.
    /// Options included in <see cref="IgnoreQueryOptions"/> are skipped.
    /// </returns>
    /// <remarks>The query stays open on the connection from <see cref="GetDisposableConnection"/> so it can be enumerated when the result executes.</remarks>
    [HttpGet]
    public virtual async Task<IActionResult> Get(ODataQueryOptions<TEntity> options, CancellationToken cancellationToken)
    {
        if (!await AuthorizeAsync(ReadPermission))
        {
            return Unauthorized();
        }

        // NOTE: Change due to: https://github.com/OData/WebApi/issues/1235
        var connection = GetDisposableConnection();
        var query = connection.Query();
        query = await ApplyMandatoryFilterAsync(query, cancellationToken);
        var results = options.ApplyTo(query, IgnoreQueryOptions);
        return Ok(results);
    }

    /// <summary>
    /// Writes the entities from the repository to the response as newline-delimited JSON.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <remarks>
    /// Responds to HTTP GET at <c>stream</c> and at <c>~/odata/[controller]/stream</c>, with content type <c>application/x-ndjson</c>.
    /// The action passes an empty <see cref="SearchOptions{TEntity}"/> to the repository and does not apply <see cref="ApplyMandatoryFilterAsync"/> or <see cref="ReadPermission"/>.
    /// </remarks>
    [HttpGet("stream")]
    [Route("~/odata/[controller]/stream")]
    public virtual async Task Stream(CancellationToken cancellationToken)
    {
        Response.ContentType = "application/x-ndjson";
        await foreach (var entity in Repository.StreamAsync(new SearchOptions<TEntity>(), cancellationToken))
        {
            await Response.WriteAsync(entity.JsonSerialize(), cancellationToken);
            await Response.WriteAsync("\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
    }

    // TODO: Can't do $expand, because entity is not from an IQueryable.. and also we don't have an ODataQueryOptions here..

    /// <summary>
    /// Gets the entity whose primary key is <paramref name="key"/> for an HTTP GET request.
    /// </summary>
    /// <param name="key">The primary key from the OData URI.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default implementation does not observe it.</param>
    /// <returns>
    /// An <see cref="OkObjectResult"/> (HTTP 200) that contains the entity when it exists and <see cref="CanViewEntityAsync"/> returns <see langword="true"/>;
    /// a <see cref="NotFoundResult"/> (HTTP 404) when no entity has <paramref name="key"/>;
    /// or an <see cref="UnauthorizedResult"/> (HTTP 401) when the entity exists but cannot be viewed.
    /// </returns>
    /// <remarks>
    /// Decorated with <see cref="EnableQueryAttribute"/>.
    /// The entity is loaded from the repository and returned directly, so query options that need a query, such as <c>$expand</c>, are not applied.
    /// This action does not call <see cref="ApplyMandatoryFilterAsync"/>.
    /// </remarks>
    [EnableQuery]
    [HttpGet]
    public virtual async Task<IActionResult> Get([FromODataUri] TKey key, CancellationToken cancellationToken)
    {
        var entity = await Repository.FindOneAsync(key);

        return entity is null
            ? NotFound() :
            !await CanViewEntityAsync(entity)
                ? Unauthorized()
                : Ok(entity);
    }

    /// <summary>
    /// Updates the entity whose primary key is <paramref name="key"/> to match <paramref name="entity"/> for an HTTP PUT request.
    /// </summary>
    /// <param name="key">The primary key from the OData URI. It must equal the key returned by <see cref="GetId"/>.</param>
    /// <param name="entity">The entity to save.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. Passed to the repository update.</param>
    /// <returns>
    /// An <see cref="Microsoft.AspNetCore.OData.Results.UpdatedODataResult{TEntity}"/> that contains the saved entity when the update succeeds.
    /// Returns a <see cref="BadRequestResult"/> (HTTP 400) when <paramref name="entity"/> is <see langword="null"/> or its key does not match <paramref name="key"/>,
    /// a <see cref="BadRequestObjectResult"/> (HTTP 400) when the model state is invalid,
    /// an <see cref="UnauthorizedResult"/> (HTTP 401) when <see cref="CanModifyEntityAsync"/> returns <see langword="false"/>,
    /// or a <see cref="NotFoundResult"/> (HTTP 404) when the update conflicts with another change and the entity no longer exists.
    /// </returns>
    /// <remarks>Calls <see cref="OnBeforeSave"/> before the update and <see cref="OnAfterSave"/> after a successful update.</remarks>
    /// <exception cref="DbUpdateConcurrencyException">The update conflicts with another change and a record with <paramref name="key"/> still exists.</exception>
    [HttpPut]
    public virtual async Task<IActionResult> Put([FromODataUri] TKey key, [FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        if (entity is null)
        {
            return BadRequest();
        }

        if (!await CanModifyEntityAsync(entity))
        {
            return Unauthorized();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!key.Equals(GetId(entity)))
        {
            return BadRequest();
        }

        try
        {
            OnBeforeSave(entity);
            await Repository.UpdateAsync(entity, ContextOptions.ForCancellationToken(cancellationToken));
            OnAfterSave(entity);
            return Updated(entity);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EntityExists(key))
            {
                return NotFound();
            }
            else { throw; }
        }
    }

    /// <summary>
    /// Inserts <paramref name="entity"/> into the entity set for an HTTP POST request.
    /// </summary>
    /// <param name="entity">The entity to insert.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. Passed to the repository insert.</param>
    /// <returns>
    /// A <see cref="Microsoft.AspNetCore.OData.Results.CreatedODataResult{TEntity}"/> that contains the inserted entity when the insert succeeds.
    /// Returns a <see cref="BadRequestResult"/> (HTTP 400) when <paramref name="entity"/> is <see langword="null"/>,
    /// a <see cref="BadRequestObjectResult"/> (HTTP 400) when the model state is invalid,
    /// or an <see cref="UnauthorizedResult"/> (HTTP 401) when <see cref="CanModifyEntityAsync"/> returns <see langword="false"/>.
    /// </returns>
    /// <remarks><see cref="SetNewId"/> assigns the key, then <see cref="OnBeforeSave"/>, the insert, and <see cref="OnAfterSave"/> run in that order.</remarks>
    [HttpPost]
    public virtual async Task<IActionResult> Post([FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        if (entity is null)
        {
            return BadRequest();
        }

        if (!await CanModifyEntityAsync(entity))
        {
            return Unauthorized();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        SetNewId(entity);

        OnBeforeSave(entity);
        await Repository.InsertAsync(entity, ContextOptions.ForCancellationToken(cancellationToken));
        OnAfterSave(entity);

        return Created(entity);
    }

    /// <summary>
    /// Applies <paramref name="patch"/> to the entity whose primary key is <paramref name="key"/> and saves the result.
    /// </summary>
    /// <param name="key">The primary key from the OData URI.</param>
    /// <param name="patch">The changed properties to apply to the stored entity.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. Passed to the repository update.</param>
    /// <returns>
    /// An <see cref="Microsoft.AspNetCore.OData.Results.UpdatedODataResult{TEntity}"/> that contains the patched entity when the update succeeds.
    /// Returns a <see cref="BadRequestObjectResult"/> (HTTP 400) when the model state is invalid,
    /// a <see cref="NotFoundResult"/> (HTTP 404) when no entity has <paramref name="key"/> or when the update conflicts with another change and the entity no longer exists,
    /// or an <see cref="UnauthorizedResult"/> (HTTP 401) when <see cref="CanModifyEntityAsync"/> returns <see langword="false"/>.
    /// </returns>
    /// <remarks>
    /// Responds to HTTP PATCH and HTTP MERGE.
    /// The patched entity is saved without calling <see cref="OnBeforeSave"/> or <see cref="OnAfterSave"/>.
    /// <paramref name="patch"/> is not checked for <see langword="null"/> before it is applied.
    /// </remarks>
    /// <exception cref="DbUpdateConcurrencyException">The update conflicts with another change and a record with <paramref name="key"/> still exists.</exception>
    [AcceptVerbs("PATCH", "MERGE")]
    public virtual async Task<IActionResult> Patch([FromODataUri] TKey key, Delta<TEntity> patch, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var entity = await Repository.FindOneAsync(key);

        if (entity is null)
        {
            return NotFound();
        }

        if (!await CanModifyEntityAsync(entity))
        {
            return Unauthorized();
        }

        patch.Patch(entity);

        try
        {
            await Repository.UpdateAsync(entity, ContextOptions.ForCancellationToken(cancellationToken));
            //db.SaveChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EntityExists(key))
            {
                return NotFound();
            }
            else { throw; }
        }

        return Updated(entity);
    }

    /// <summary>
    /// Deletes the entity whose primary key is <paramref name="key"/> for an HTTP DELETE request.
    /// </summary>
    /// <param name="key">The primary key from the OData URI.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. Passed to the repository delete.</param>
    /// <returns>
    /// A <see cref="NoContentResult"/> (HTTP 204) when the entity is deleted.
    /// Returns a <see cref="NotFoundResult"/> (HTTP 404) when no entity has <paramref name="key"/>,
    /// or an <see cref="UnauthorizedResult"/> (HTTP 401) when <see cref="CanModifyEntityAsync"/> returns <see langword="false"/>.
    /// </returns>
    [HttpDelete]
    public virtual async Task<IActionResult> Delete([FromODataUri] TKey key, CancellationToken cancellationToken)
    {
        var entity = await Repository.FindOneAsync(key);

        if (entity is null)
        {
            return NotFound();
        }

        if (!await CanModifyEntityAsync(entity))
        {
            return Unauthorized();
        }

        await Repository.DeleteAsync(entity, ContextOptions.ForCancellationToken(cancellationToken));

        return NoContent();
    }

    #endregion Public Methods

    #region Non-Public Methods

    /// <summary>
    /// Determines whether a record with the given primary key exists in the data store.
    /// </summary>
    /// <param name="key">The primary key to look up.</param>
    /// <returns><see langword="true"/> when a record with <paramref name="key"/> exists; otherwise, <see langword="false"/>.</returns>
    /// <remarks><see cref="Put"/> and <see cref="Patch"/> call this method after a concurrency conflict to choose between a not-found response and rethrowing.</remarks>
    protected virtual bool EntityExists(TKey key) => Repository.FindOne(key) is not null;

    /// <summary>
    /// Gets the primary key value from <paramref name="entity"/>.
    /// </summary>
    /// <param name="entity">The entity whose primary key is required.</param>
    /// <returns>The primary key of <paramref name="entity"/>.</returns>
    protected abstract TKey GetId(TEntity entity);

    /// <summary>
    /// Assigns a new primary key to <paramref name="entity"/> before <see cref="Post"/> inserts it.
    /// </summary>
    /// <param name="entity">The entity that is about to be inserted.</param>
    /// <remarks>
    /// This is typically required when <typeparamref name="TKey"/> is <see cref="Guid"/> or <see cref="string"/>.
    /// Numeric keys generated by the database usually do not need a value assigned here.
    /// </remarks>
    protected abstract void SetNewId(TEntity entity);

    /// <summary>
    /// Applies filters that must always be included for the current user, such as a tenant restriction, so the query does not return another tenant's data.
    /// </summary>
    /// <param name="query">The query to filter.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>The filtered query. The default implementation returns <paramref name="query"/> unchanged.</returns>
    protected virtual async Task<IQueryable<TEntity>> ApplyMandatoryFilterAsync(IQueryable<TEntity> query, CancellationToken cancellationToken) =>
        // Do nothing, by default
        await Task.FromResult(query);

    /// <summary>
    /// Determines whether the current user may view <paramref name="entity"/>.
    /// </summary>
    /// <param name="entity">The entity to test.</param>
    /// <returns><see langword="true"/> when <see cref="AuthorizeAsync"/> succeeds for <see cref="ReadPermission"/>; otherwise, <see langword="false"/>.</returns>
    /// <remarks>The default implementation ignores <paramref name="entity"/> and evaluates <see cref="ReadPermission"/> only.</remarks>
    protected virtual async Task<bool> CanViewEntityAsync(TEntity entity) => await AuthorizeAsync(ReadPermission);

    /// <summary>
    /// Determines whether the current user may insert, update, or delete <paramref name="entity"/>.
    /// </summary>
    /// <param name="entity">The entity to test.</param>
    /// <returns><see langword="true"/> when <see cref="AuthorizeAsync"/> succeeds for <see cref="WritePermission"/>; otherwise, <see langword="false"/>.</returns>
    /// <remarks>The default implementation ignores <paramref name="entity"/> and evaluates <see cref="WritePermission"/> only.</remarks>
    protected virtual async Task<bool> CanModifyEntityAsync(TEntity entity) => await AuthorizeAsync(WritePermission);

    /// <summary>
    /// Runs immediately before <see cref="Post"/> or <see cref="Put"/> inserts or updates <paramref name="entity"/>, for example to set a timestamp.
    /// </summary>
    /// <param name="entity">The entity that is about to be inserted or updated.</param>
    /// <remarks>The default implementation does nothing. <see cref="Patch"/> does not call this method.</remarks>
    protected virtual void OnBeforeSave(TEntity entity)
    {
    }

    /// <summary>
    /// Runs immediately after <see cref="Post"/> or <see cref="Put"/> inserts or updates <paramref name="entity"/>, for example to send a notification.
    /// </summary>
    /// <param name="entity">The entity that was inserted or updated.</param>
    /// <remarks>The default implementation does nothing. <see cref="Patch"/> does not call this method.</remarks>
    protected virtual void OnAfterSave(TEntity entity)
    {
    }

    /// <summary>
    /// Evaluates whether the current user satisfies the authorization policy named by <paramref name="policyName"/>.
    /// </summary>
    /// <param name="policyName">The name of the policy to evaluate.</param>
    /// <returns>
    /// <see langword="true"/> when <paramref name="policyName"/> is <see langword="null"/> or empty, or when the policy evaluation succeeds;
    /// <see langword="false"/> when <see cref="AuthorizationService"/> is <see langword="null"/> or the policy evaluation fails.
    /// </returns>
    protected virtual async Task<bool> AuthorizeAsync(string policyName)
    {
        if (string.IsNullOrEmpty(policyName))
        {
            return true;
        }

        if (AuthorizationService is null)
        {
            return false;
        }

        var result = await AuthorizationService.AuthorizeAsync(User, policyName);
        return result.Succeeded;
    }

    #endregion Non-Public Methods

    /// <summary>
    /// Gets an open connection to the data store, creating and caching it on the first call.
    /// </summary>
    /// <returns>The cached <see cref="IRepositoryConnection{TEntity}"/>. <see cref="Dispose(bool)"/> disposes it.</returns>
    protected IRepositoryConnection<TEntity> GetDisposableConnection() => disposableConnection ??= Repository.OpenConnection();

    #region IDisposable Support

    private bool disposedValue = false; // To detect redundant calls

    /// <summary>
    /// Disposes the cached repository connection when <paramref name="disposing"/> is <see langword="true"/>.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> to dispose the connection opened by <see cref="GetDisposableConnection"/>; <see langword="false"/> to leave it undisposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                disposableConnection?.Dispose();
            }

            // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
            // TODO: set large fields to null.

            disposedValue = true;
        }
    }

    // TODO: override a finalizer only if Dispose(bool disposing) above has code to free unmanaged resources.
    // ~GenericODataController() {
    //   // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
    //   Dispose(false);
    // }

    // This code added to correctly implement the disposable pattern.
    /// <summary>
    /// Releases the cached repository connection used by this controller.
    /// </summary>
    public void Dispose() =>
        // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        Dispose(true);// TODO: uncomment the following line if the finalizer is overridden above.// GC.SuppressFinalize(this);

    #endregion IDisposable Support
}