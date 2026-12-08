using InstanaErrorMonitor.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// IIS integration
builder.Services.Configure<IISServerOptions>(options =>
    options.AutomaticAuthentication = false);

// Shared services
var cs       = builder.Configuration.GetConnectionString("SqlServer")!;
var agentUrl = builder.Configuration["Instana:AgentUrl"]!;
builder.Services.AddSingleton(new DatabaseService(cs));
builder.Services.AddSingleton(new InstanaService(agentUrl));
builder.Services.AddHttpClient();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Errors}/{action=Index}/{id?}");

app.Run();
