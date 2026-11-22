using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace DoxieDummy;

/// <summary>
/// Hosts the sample web application used to exercise documentation generation.
/// </summary>
public class Program
{
    /// <summary>
    /// Builds the host and runs the application.
    /// </summary>
    /// <param name="args">The command-line arguments passed to the generic host.</param>
    public static void Main(string[] args) => CreateHostBuilder(args).Build().Run();

    /// <summary>
    /// Creates the generic host and configures it to use <see cref="Startup"/>.
    /// </summary>
    /// <param name="args">The command-line arguments passed to <see cref="Host.CreateDefaultBuilder(string[])"/>.</param>
    /// <returns>The configured <see cref="IHostBuilder"/>.</returns>
    public static IHostBuilder CreateHostBuilder(string[] args) => Host.CreateDefaultBuilder(args)
        .ConfigureWebHostDefaults(webBuilder => webBuilder.UseStartup<Startup>());
}