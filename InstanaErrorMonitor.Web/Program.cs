using InstanaErrorMonitor.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

// IIS integration (inprocess + outofprocess)
builder.Services.AddControllersWithViews();
builder.Services.Configure<IISServerOptions>(options =>
    options.AutomaticAuthentication = false);
builder.WebHost.UseIISIntegration();

// Shared services
var cs       = builder.Configuration.GetConnectionString("SqlServer")!;
var agentUrl = builder.Configuration["Instana:AgentUrl"]!;
builder.Services.AddSingleton(new DatabaseService(cs));
builder.Services.AddSingleton(new InstanaService(agentUrl));
builder.Services.AddHttpClient();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Errors/Error");

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Errors}/{action=Index}/{id?}");

app.Run();
