namespace CrudApi
{
    #region Using Directives

    using CrudApi.Data;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using NKit.Data.DB.LINQ;
    using NKit.Extensions;
    using Microsoft.Extensions.DependencyInjection;

    #endregion //Using Directives

    public class Startup
    {
        #region Constructors

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        #endregion //Constructors

        #region Properties

        public IConfiguration Configuration { get; }

        #endregion //Properties

        #region Initialization Methods

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureMvcServices(services);
            ServiceConfigurator.ConfigureNKitServices(Configuration, services);
            //Register your own services here.
            string version = NKit.Utilities.Information.GetEntryAssemblyVersion();
            ServiceConfigurator.ConfigureSwaggerServices(Configuration, services, $"v{version}", "Crud API Service", "An API that allows for interfacing with the data contained in the CrudApi database.");
        }

        private void ConfigureMvcServices(IServiceCollection services)
        {
            services.AddControllersWithViews(options => options.EnableEndpointRouting = false);
            var mvcBuilder = services.AddControllersWithViews();
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.AccessDeniedPath = "/Forbidden";
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        // By injecting the Rabbit consumers in this method's signature the singleton instances will get constructed.
        public void Configure(
            IApplicationBuilder app,
            IWebHostEnvironment env,
            DbRepo dbRepo)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            ConfigureNKitMiddleware(app);
            ConfigureDatabase(app);

            ConfigureSwagger(app);
            app.UseHttpsRedirection();
            ConfigureFiles(app);
            ConfigureRouting(app);
            ConfigureAuthentication(app);
            ConfigureEndpoints(app);

            app.Use((context, next) =>
            {
                context.Request.EnableBuffering(); //Allows reading the web request body multiple times.
                return next();
            });

            //Routing to controller actions in ASP.NET Core: https://docs.microsoft.com/en-us/aspnet/core/mvc/controllers/routing?view=aspnetcore-6.0
            //Routing in ASP.NET Core: https://docs.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-6.0
        }

        private void ConfigureNKitMiddleware(IApplicationBuilder app)
        {
            app.UseNKitHttpExceptionHandlerMiddleware<DbRepo>();
        }

        private void ConfigureDatabase(IApplicationBuilder app)
        {
            app.UpdateNKitDatabase<DbRepo>();
        }

        private void ConfigureSwagger(IApplicationBuilder app)
        {
            // Enable middleware to serve generated Swagger as a JSON endpoint: https://docs.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-5.0&tabs=visual-studio
            app.UseSwagger(swaggerOptions =>
            {
            });
            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), specifying the Swagger JSON endpoint: https://docs.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-5.0&tabs=visual-studio
            app.UseSwaggerUI(swaggerOptions =>
            {
                swaggerOptions.SwaggerEndpoint("/swagger/v1/swagger.json", "Crud API Service");
                swaggerOptions.RoutePrefix = "api"; //Ensures that the Swagger UI is displayed at the base URI.
            });
        }

        private void ConfigureFiles(IApplicationBuilder app)
        {
            app.UseDefaultFiles();
            app.UseStaticFiles();
        }

        private void ConfigureRouting(IApplicationBuilder app)
        {
            app.UseRouting();
        }

        private void ConfigureAuthentication(IApplicationBuilder app)
        {
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCookiePolicy(new CookiePolicyOptions()
            {
                MinimumSameSitePolicy = Microsoft.AspNetCore.Http.SameSiteMode.Strict
            });
        }

        private void ConfigureEndpoints(IApplicationBuilder app)
        {
            app.UseEndpoints(endpointRouteBuilder =>
            {
                //endpoints.MapControllers(); //Routes for API controllers.
                endpointRouteBuilder.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}",
                    defaults: new { controller = "Home", action = "Index" });
            });
        }

        #endregion //Initialization Methods
    }
}
