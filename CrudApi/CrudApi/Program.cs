#region Methods

using CrudApi;
using NKit.Extensions;

#endregion //Methods

public class Program
{
    #region Methods

    /// <summary>
    /// Architectural Principles: https://docs.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles#dependency-inversion
    /// ASP.NET Core fundamentals: https://docs.microsoft.com/en-us/aspnet/core/fundamentals/?view=aspnetcore-5.0&tabs=macos
    /// Host: https://docs.microsoft.com/en-us/aspnet/core/fundamentals/?view=aspnetcore-5.0&tabs=linux#host
    /// Configuring Kestrel Web Server: https://docs.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel?view=aspnetcore-5.0
    /// </summary>
    /// <param name="args"></param>
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            CreateWebHostBuilder(args).Build().Run();
        }
        else
        {
            CreateConsoleAppHost(args);
        }
    }

    public static IHostBuilder CreateWebHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureNKitLogging()
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
                webBuilder.UseNKitHostUrl();
            }).UseWindowsService();

    #endregion //Methods

    #region Console App

    public static void CreateConsoleAppHost(string[] args) =>
        Host.CreateDefaultBuilder()
             .ConfigureNKitLogging()
             .ConfigureServices(ConfigureConsoleAppServices)
             .ConfigureServices(services => services.AddSingleton<ConsoleAppLauncher>())
             .Build()
             .Services
             .GetService<ConsoleAppLauncher>()
             .Launch(args);

    private static void ConfigureConsoleAppServices(HostBuilderContext hostContext, IServiceCollection services)
    {
        services.AddSingleton<ConsoleApp>();
        ServiceConfigurator.ConfigureNKitServices(configuration: null, services);
        //Register your own services here.
    }

    #endregion //Console App
}