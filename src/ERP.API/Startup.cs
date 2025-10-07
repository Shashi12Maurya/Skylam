using ERP.Api.Helper;
using ERP.DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.Text;

namespace ERP.API
{
    public class Startup
    {
        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
		.AddJsonFile("factories.json", optional: false, reloadOnChange: true) 
                .AddEnvironmentVariables();
            if (env.IsDevelopment())
            {
                // This reads the configuration keys from the secret store.
                // For more details on using the user secret store see http://go.microsoft.com/fwlink/?LinkID=532709
                //builder.AddUserSecrets();
            }
            Configuration = builder.Build();
        }

        public IConfigurationRoot Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            string sqlConnectionString = Configuration.GetConnectionString("ERPConnection");
            bool useInMemoryProvider = false;// bool.Parse(Configuration.GetConnectionString("InMemoryProvider"));

            services.AddDbContext<DBContext>(options =>
            {
                switch (useInMemoryProvider)
                {
                    case true:
                        options.UseInMemoryDatabase();
                        break;
                    default:
                        options.UseSqlServer(sqlConnectionString);//,b => b.MigrationsAssembly("IK.API"));
                        break;
                }
            });



            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII
                        .GetBytes(Configuration.GetSection("AppSettings:Token").Value)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            services.Configure<FormOptions>(x => x.ValueCountLimit = 4096);
            services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = 552428800;
            });

            services.Configure<FormOptions>(x => x.MultipartBodyLengthLimit = 552428800);

            // Add framework services.
            services.AddCors();

            services.AddRouting();
            services.AddControllers();

            //services.AddMvcCore()
            //     .AddJsonFormatters();

            //Add InMemory Cache service.
            services.AddMemoryCache();
            // Add functionality to inject IOptions<T>
            services.AddOptions();
            // Add our Config object so it can be injected
            services.Configure<ApplicationSettings>(Configuration.GetSection("ApplicationSettings"));
            services.AddSingleton<IConfigurationRoot>(Configuration);   // IConfigurationRoot
            // *If* you need access to generic IConfiguration this is **required**
            services.AddSingleton<IConfiguration>(Configuration);
            // Register HttpClient for the service in ConfigureServices(IServiceCollection services)

            services.AddHttpClient();

            // Load factories from the configuration
            var factoriesConfig = Configuration.GetSection("Factories").Get<Dictionary<string, FactoryModel>>();

          // Register factories as a singleton service
            services.AddSingleton(factoriesConfig);
            services.AddSingleton<IFactoryService, FactoryService>();
            services.AddSingleton<ProductWebhookService>();
            services.AddSingleton<BuyerWebhookService>();
            services.AddSingleton<OrderWebhookService>();
            services.AddSingleton<FinishWebhookService>();
            services.AddSingleton<ProductBrandWebhookService>();
            services.AddSingleton<ProductCategoryWebhookService>();
            services.AddSingleton<ProductColorWebhookService>();
            services.AddSingleton<ProductHSNWebhookService>();
            services.AddSingleton<ProductSizeWebhookService>();
            services.AddSingleton<ProductSubCategoryWebhookService>();
            services.AddSingleton<ProductUnitWebhookService>();
            services.AddSingleton<ThicknessWebhookService>();
            services.AddSingleton<MasterFinishWebhookService>();
            services.AddSingleton<BuyerCityWebhookService>();
            services.AddSingleton<BuyerStateWebhookService>();
            services.AddSingleton<BuyerCountryWebhookService>();
            services.AddSingleton<ProductStatusWebhookService>();
            services.AddSingleton<ProductTaxWebhookService>();
            services.AddSingleton<DispatchWebhookService>();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            //loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            //loggerFactory.AddDebug();

            app.UseStaticFiles();
            // Add MVC to the request pipeline.

            app.UseCors(builder =>
                builder.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod());

            //app.UseExceptionHandler(
            //  builder =>
            //  {
            //      builder.Run(
            //        async context =>
            //        {
            //            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            //            context.Response.Headers.Add("Access-Control-Allow-Origin", "*");

            //            var error = context.Features.Get<IExceptionHandlerFeature>();
            //            if (error != null)
            //            {
            //                //context.Response.AddApplicationError(error.Error.Message);
            //                await context.Response.WriteAsync(error.Error.Message).ConfigureAwait(false);
            //            }
            //        });
            //  });

            //app.UseMvc(routes =>
            //{
            //    routes.MapRoute(
            //        name: "default",
            //        template: "{controller=Home}/{action=Index}/{id?}");

            //    // Uncomment the following line to add a route for porting Web API 2 controllers.
            //    //routes.MapWebApiRoute("DefaultApi", "api/{controller}/{id?}");
            //});

            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            //app.UseRouting();
            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
            //});

            //app.UseEndpoints(endpoints =>
            //{
            //    // Mapping of endpoints goes here:
            //    endpoints.MapControllers();
            //    endpoints.MapRazorPages();
            //});

            //DbInitializer.Initialize(app.ApplicationServices);

        }
    }
}
