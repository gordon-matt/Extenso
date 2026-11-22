using Microsoft.Extensions.DependencyInjection;

namespace Extenso.Data.Entity.AutoMapper;

/// <summary>
/// Provides methods that register AutoMapper-backed entity repositories.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="Extenso.Data.Entity.IEntityModelMapper{TEntity, TModel}"/> with <see cref="AutoMapperEntityModelMapper{TEntity, TModel}"/> and <see cref="Extenso.Data.Entity.IMappedRepository{TModel, TEntity}"/> with <see cref="Extenso.Data.Entity.MappedEntityFrameworkRepository{TModel, TEntity}"/> as scoped services.
        /// </summary>
        /// <returns>The same service collection, so calls can be chained.</returns>
        /// <remarks>
        /// Register an <see cref="global::AutoMapper.IMapper"/> for the mapper and an <see cref="Extenso.Data.Entity.IDbContextFactory"/> for the repository.
        /// This method does not register either of those services.
        /// </remarks>
        public IServiceCollection AddAutoMapperEntityFrameworkRepository()
        {
            services.AddScoped(typeof(IEntityModelMapper<,>), typeof(AutoMapperEntityModelMapper<,>));
            services.AddScoped(typeof(IMappedRepository<,>), typeof(MappedEntityFrameworkRepository<,>));
            return services;
        }
    }
}
