namespace CrudApi
{
    #region Using Directives

    using CrudApi.Data;
    using Microsoft.OpenApi.Models;
    using NKit.Extensions;
    using NKit.Settings;
    using NKit.Settings.Default;
    using NKit.Utilities;

    #endregion //Using Directives

    public class ServiceConfigurator
    {
        #region Methods

        /// <summary>
        /// Configures and registers all NKit settings and services.
        /// </summary>
        /// <param name="services">Service collection</param>
        public static void ConfigureNKitServices(IConfiguration configuration, IServiceCollection services)
        {
            configuration = configuration ?? NKitSettings.GetConfiguration();
            services.RegisterDefaultNKitSettings(
                configuration,
                out NKitGeneralSettings generalSettings,
                out NKitWebApiControllerSettings webApiSettings,
                out NKitHttpExceptionHandlerMiddlewareSettings httpExceptionHandlerMiddlewareSettings,
                out NKitWebApiClientSettings webApiClientSettings,
                out NKitDbContextSettings databaseSettings,
                out NKitLoggingSettings loggingSettings,
                out NKitEmailClientServiceSettings emailSettings,
                "Startup");
            services.RegisterDefaultNKitServices<DbRepo, EmailSender, LoggingManager>(configuration);
        }

        public static void ConfigureSwaggerServices(IConfiguration configuration, IServiceCollection services, string version, string title, string description)
        {
            configuration = configuration ?? NKitSettings.GetConfiguration();
            // Register the Swagger generator, defining 1 or more Swagger documents: https://docs.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-5.0&tabs=visual-studio
            services.AddSwaggerGen(swaggerOptions =>
            {
                swaggerOptions.SwaggerDoc("v1", new OpenApiInfo()
                {
                    Version = version,
                    Title = title,
                    Description = description,
                    Contact = new OpenApiContact()
                    {
                        Name = "Paul Kolozsvari",
                        Email = "paul@datasmith.co.za",
                        Url = new Uri("http://www.datasmith.co.za"),
                    }
                });
                // Set the comments path for the Swagger JSON and UI.
                AssemblyReader.GetAllXMlDocumenationFilePaths().ForEach(p => swaggerOptions.IncludeXmlComments(p));
            });
        }

        #endregion //Methods
    }
}
