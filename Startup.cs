using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Localization;
using netcore6Project.Resources;

public class Startup
{
    public static string ConnectionString { get; private set; }
    public static string ConnectionStringsEvent { get; private set; }

    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
        netcore6Project.Config.AppSetting.Configuration = Configuration;
        ConnectionString = Configuration.GetConnectionString("DefaultConnection");
        ConnectionStringsEvent = Configuration.GetConnectionString("DefaultConnectionEvent"); 
    }

    public void ConfigureServices(IServiceCollection services)
    {

        services.AddLocalization(opts => {
                opts.ResourcesPath = "Resources";
            });

        services.Configure<CookiePolicyOptions>(options =>
        {
            // This lambda determines whether user consent for non-essential cookies is needed for a given request.
            options.CheckConsentNeeded = context => false; // Default is true, modify in 13/8/2019 11:42 AM
            options.MinimumSameSitePolicy = SameSiteMode.None;
        });

        services.AddSession(options =>
        {
            // Set a short timeout for easy testing.
            options.IdleTimeout = TimeSpan.FromHours(12);
        });

        services.AddMvc()
                .AddViewLocalization()
                .AddDataAnnotationsLocalization(options =>
                {
                    options.DataAnnotationLocalizerProvider = (type, factory) =>
                    {
                        var assemblyName = new AssemblyName(typeof(SharedResource).GetTypeInfo().Assembly.FullName);
                        return factory.Create("SharedResource", assemblyName.Name);
                    };
                });

        services.Configure<RequestLocalizationOptions> (opts => {
            var supportedCultures = new List<CultureInfo>
            {
                new("en-GB"),
                new("zh-Hans"),
            };

            opts.DefaultRequestCulture = new RequestCulture(culture: "en-GB", uiCulture: "en-GB");
            // Formatting numbers, dates, etc.
            opts.SupportedCultures = supportedCultures;
            // UI strings that we have localized.
            opts.SupportedUICultures = supportedCultures;
            opts.RequestCultureProviders.Insert(0, new QueryStringRequestCultureProvider());
            opts.RequestCultureProviders.Insert(1, new QueryStringRequestCultureProvider());
        });
        //Console.WriteLine($"Current Culture: {CultureInfo.CurrentCulture.Name}");
        services.Configure<CookiePolicyOptions>(options =>
        {
            // This lambda determines whether user consent for non-essential cookies is needed for a given request.
            options.CheckConsentNeeded = context => true;
            options.MinimumSameSitePolicy = SameSiteMode.None;
        });

        services.AddSingleton<LocService>();
    }

    public void Configure(IApplicationBuilder app, WebApplication web, IWebHostEnvironment env)
    {
        app.UseHttpsRedirection();
        app.UseCookiePolicy();
    }
}