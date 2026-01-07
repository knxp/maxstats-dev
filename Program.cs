using MaxStatsDev.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();  // Enables IMemoryCache

builder.Services.AddHttpClient();
builder.Services.AddScoped<FaceitApiService>();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "teamOverview",
    pattern: "{teamId}/{action=overview}",
    defaults: new { controller = "Team" });

app.Run();