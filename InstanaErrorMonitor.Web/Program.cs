using InstanaErrorMonitor.Shared.Services;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// IIS integration
builder.Services.AddControllersWithViews();
builder.Services.Configure<IISServerOptions>(options =>
    options.AutomaticAuthentication = false);
builder.WebHost.UseIISIntegration();

// Persist DataProtection keys to disk so antiforgery tokens survive app pool recycles
var keysFolder = Path.Combine(builder.Environment.ContentRootPath, "dataprotection-keys");
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("InstanaErrorMonitor");

// Shared services
var cs       = builder.Configuration.GetConnectionString("SqlServer")!;
var agentUrl = builder.Configuration["Instana:AgentUrl"]!;
builder.Services.AddSingleton(new DatabaseService(cs));
builder.Services.AddSingleton(new InstanaService(agentUrl));
builder.Services.AddHttpClient();

var app = builder.Build();

// Set PathBase for IIS sub-application (/instana-monitor)
// IIS passes ASPNETCORE_APPL_PATH env var automatically with UseIISIntegration
app.UsePathBase(builder.Configuration["PathBase"] ?? "");

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Errors/Error");

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Errors}/{action=Index}/{id?}");

app.Run();
