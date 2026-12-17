using System.Globalization;
using Microsoft.AspNetCore.Localization;
using netcore6Project.Config;

var builder = WebApplication.CreateBuilder(args);

var startup = new Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);

var configuration = builder.Configuration;

builder.Services.Configure<GlobalSettings>(configuration.GetSection("GlobalSettings"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// app.UseForwardedHeaders();

app.UseRouting();

// var options = app.Services.GetService<IOptions<RequestLocalizationOptions>>();

var supportedCultures = new[]
{
    new CultureInfo("en-GB"),
    new CultureInfo("zh-Hans")
};

var requestLocalizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-GB"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

app.UseRequestLocalization(requestLocalizationOptions);

// app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();