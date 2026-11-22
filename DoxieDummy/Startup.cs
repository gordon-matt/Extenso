using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DoxieDummy;

/// <summary>
/// Configures the sample host used to exercise documentation generation.
/// </summary>
public class Startup
{
    // This method gets called by the runtime. Use this method to add services to the container.
    // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
    /// <summary>
    /// Registers services for the sample host. This sample adds none.
    /// </summary>
    /// <param name="services">The service collection supplied by the host.</param>
    public void ConfigureServices(IServiceCollection services)
    {
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    /// <summary>
    /// Configures the request pipeline to write <c>Hello World!</c>.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <param name="env">The hosting environment. The developer exception page is enabled when this is the development environment.</param>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.Run(async (context) => await context.Response.WriteAsync("Hello World!"));
    }
}