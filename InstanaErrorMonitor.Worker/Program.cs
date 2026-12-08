using InstanaErrorMonitor.Shared.Services;
using InstanaErrorMonitor.Worker;

var builder = Host.CreateApplicationBuilder(args);

// Runs as Windows Service
builder.Services.AddWindowsService(options =>
    options.ServiceName = "InstanaErrorMonitor");

// Config
var cs         = builder.Configuration.GetConnectionString("SqlServer")!;
var agentUrl   = builder.Configuration["Instana:AgentUrl"]!;
var intervalSec = builder.Configuration.GetValue<int>("Worker:IntervalSeconds", 30);

// Services
builder.Services.AddSingleton(new DatabaseService(cs));
builder.Services.AddSingleton(new InstanaService(agentUrl));
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// Worker
builder.Services.AddHostedService<MonitorWorker>();

var host = builder.Build();
host.Run();
