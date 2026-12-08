using InstanaErrorMonitor.Models;
using InstanaErrorMonitor.Services;

namespace InstanaErrorMonitor.Forms;

public partial class MainForm : Form
{
    private readonly DatabaseService _dbService;
    private readonly InstanaService  _instanaService;
    private readonly System.Windows.Forms.Timer _autoTimer;

    public MainForm(DatabaseService dbService, InstanaService instanaService)
    {
        _dbService      = dbService;
        _instanaService = instanaService;
        InitializeComponent();

        _autoTimer          = new System.Windows.Forms.Timer();
        _autoTimer.Interval = 30_000;
        _autoTimer.Tick    += async (s, e) => await RunMonitorCycleAsync();
    }

    // ── Load ──────────────────────────────────────────────────────────────
    private async void MainForm_Load(object sender, EventArgs e)
    {
        await RefreshGridAsync();
        await CheckConnectionsAsync();
    }

    // ── Refresh grid ──────────────────────────────────────────────────────
    private async Task RefreshGridAsync()
    {
        try
        {
            var errors = await _dbService.GetAllErrorsAsync();
            dataGridErrors.DataSource = errors;
            lblTotal.Text = $"Total registros: {errors.Count}";
        }
        catch (Exception ex)
        {
            ShowError($"Error al leer la tabla: {ex.Message}");
        }
    }

    // ── Check connections ─────────────────────────────────────────────────
    private async Task CheckConnectionsAsync()
    {
        bool dbOk      = await _dbService.TestConnectionAsync();
        bool instanaOk = await _instanaService.TestConnectionAsync();

        lblStatusDb.Text      = dbOk      ? "✅ SQL Server conectado"     : "❌ SQL Server desconectado";
        lblStatusDb.ForeColor = dbOk      ? Color.LimeGreen              : Color.OrangeRed;

        lblStatusInstana.Text      = instanaOk ? "✅ Instana Agent activo"   : "❌ Instana Agent no responde";
        lblStatusInstana.ForeColor = instanaOk ? Color.LimeGreen            : Color.OrangeRed;
    }

    // ── Monitor cycle: send ERR + NA to Instana ───────────────────────────
    private async Task RunMonitorCycleAsync()
    {
        try
        {
            var errors   = await _dbService.GetErrorsByStatusAsync("ERR");
            var warnings = await _dbService.GetErrorsByStatusAsync("NA");
            var toSend   = errors.Concat(warnings).ToList();

            int sent = 0;
            foreach (var err in toSend)
            {
                bool ok = await _instanaService.SendEventAsync(err);
                if (ok) sent++;
            }

            AppendLog($"[{DateTime.Now:HH:mm:ss}] Ciclo completado: {sent}/{toSend.Count} eventos enviados a Instana.");
        }
        catch (Exception ex)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] ERROR en ciclo: {ex.Message}");
        }
    }

    // ── Button handlers ───────────────────────────────────────────────────
    private async void btnRefresh_Click(object sender, EventArgs e)
        => await RefreshGridAsync();

    private async void btnCheckConn_Click(object sender, EventArgs e)
        => await CheckConnectionsAsync();

    private async void btnSendInstana_Click(object sender, EventArgs e)
    {
        btnSendInstana.Enabled = false;
        AppendLog($"[{DateTime.Now:HH:mm:ss}] Enviando errores a Instana...");
        await RunMonitorCycleAsync();
        btnSendInstana.Enabled = true;
    }

    private async void btnAddTest_Click(object sender, EventArgs e)
    {
        using var dlg = new AddErrorForm();
        if (dlg.ShowDialog() == DialogResult.OK && dlg.NewError != null)
        {
            try
            {
                await _dbService.InsertErrorAsync(dlg.NewError);
                AppendLog($"[{DateTime.Now:HH:mm:ss}] Error insertado: {dlg.NewError.CodigoBanco} [{dlg.NewError.EstadoBa}]");
                await RefreshGridAsync();
            }
            catch (Exception ex)
            {
                ShowError($"No se pudo insertar: {ex.Message}");
            }
        }
    }

    private void btnAutoMonitor_Click(object sender, EventArgs e)
    {
        if (_autoTimer.Enabled)
        {
            _autoTimer.Stop();
            btnAutoMonitor.Text      = "▶ Iniciar Monitor Automático";
            btnAutoMonitor.BackColor = Color.FromArgb(0, 90, 170);
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Monitor automático DETENIDO.");
        }
        else
        {
            _autoTimer.Start();
            btnAutoMonitor.Text      = "⏹ Detener Monitor Automático";
            btnAutoMonitor.BackColor = Color.FromArgb(16, 124, 16);
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Monitor automático INICIADO (cada 30 seg).");
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────
    private void AppendLog(string message)
    {
        if (txtLog.InvokeRequired)
            txtLog.Invoke(() => AppendLog(message));
        else
        {
            txtLog.AppendText(message + Environment.NewLine);
            txtLog.ScrollToCaret();
        }
    }

    private static void ShowError(string msg)
        => MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
