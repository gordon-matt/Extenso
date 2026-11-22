using Microsoft.Extensions.DependencyInjection;

namespace Extenso.Data.Entity;

/// <summary>
/// Provides methods that register Entity Framework repositories.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="IRepository{TEntity}"/> with <see cref="EntityFrameworkRepository{TEntity}"/> as a scoped service.
        /// </summary>
        /// <returns>The same service collection, so calls can be chained.</returns>
        /// <remarks>Register an <see cref="IDbContextFactory"/> separately. This method does not register one.</remarks>
        public IServiceCollection AddEntityFrameworkRepository()
        {
            services.AddScoped(typeof(IRepository<>), typeof(EntityFrameworkRepository<>));
            return services;
        }

        /// <summary>
        /// Registers <see cref="IEntityModelMapper{TEntity, TModel}"/> with <see cref="ExtensoEntityModelMapper{TEntity, TModel}"/> and <see cref="IMappedRepository{TModel, TEntity}"/> with <see cref="MappedEntityFrameworkRepository{TModel, TEntity}"/> as scoped services.
        /// </summary>
        /// <returns>The same service collection, so calls can be chained.</returns>
        /// <remarks>Register an <see cref="IDbContextFactory"/> separately. This method does not register one.</remarks>
        public IServiceCollection AddExtensoMapperEntityFrameworkRepository()
        {
            services.AddScoped(typeof(IEntityModelMapper<,>), typeof(ExtensoEntityModelMapper<,>));
            services.AddScoped(typeof(IMappedRepository<,>), typeof(MappedEntityFrameworkRepository<,>));
            return services;
        }
    }
}
