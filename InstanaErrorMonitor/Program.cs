using Microsoft.Extensions.Configuration;
using InstanaErrorMonitor.Forms;
using InstanaErrorMonitor.Services;

ApplicationConfiguration.Initialize();

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

string connectionString = config.GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException("ConnectionString 'SqlServer' not found.");

string instanaUrl = config["Instana:AgentUrl"]
    ?? "http://localhost:42699/com.instana.plugin.generic.event";

var dbService      = new DatabaseService(connectionString);
var instanaService = new InstanaService(instanaUrl);

Application.Run(new MainForm(dbService, instanaService));
