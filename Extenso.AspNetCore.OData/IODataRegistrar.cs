using Microsoft.AspNetCore.OData;

namespace Extenso.AspNetCore.OData;

/// <summary>
/// Defines a contract for registering OData routes in an application.
/// </summary>
public interface IODataRegistrar
{
    /// <summary>
    /// Registers one or more OData routes for use in the application.
    /// </summary>
    /// <param name="options">The <see cref="ODataOptions"/> that receives the route and entity data model configuration.</param>
    void Register(ODataOptions options);
}