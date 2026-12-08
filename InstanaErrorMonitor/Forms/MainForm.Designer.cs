namespace InstanaErrorMonitor.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private DataGridView dataGridErrors   = null!;
    private Button       btnRefresh       = null!;
    private Button       btnCheckConn     = null!;
    private Button       btnSendInstana   = null!;
    private Button       btnAddTest       = null!;
    private Button       btnAutoMonitor   = null!;
    private RichTextBox  txtLog           = null!;
    private Label        lblStatusDb      = null!;
    private Label        lblStatusInstana = null!;
    private Label        lblTotal         = null!;
    private Panel        panelTop         = null!;
    private Panel        panelStatus      = null!;
    private SplitContainer splitMain      = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.Text          = "Instana Error Monitor  —  192.168.1.26";
        this.Size          = new Size(1050, 700);
        this.MinimumSize   = new Size(800, 550);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor     = Color.FromArgb(245, 245, 245);
        this.Font          = new Font("Segoe UI", 9f);

        // ── Status bar (top) ─────────────────────────────────────────────
        panelStatus = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 36,
            BackColor = Color.FromArgb(30, 30, 30),
            Padding   = new Padding(8, 0, 8, 0)
        };
        lblStatusDb      = new Label { AutoSize = true, ForeColor = Color.White, Top = 10, Left = 8,   Text = "Verificando SQL..." };
        lblStatusInstana = new Label { AutoSize = true, ForeColor = Color.White, Top = 10, Left = 260, Text = "Verificando Instana..." };
        lblTotal         = new Label { AutoSize = true, ForeColor = Color.LightGray, Top = 10, Left = 560, Text = "" };
        panelStatus.Controls.AddRange(new Control[] { lblStatusDb, lblStatusInstana, lblTotal });

        // ── Toolbar ──────────────────────────────────────────────────────
        panelTop = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 48,
            BackColor = Color.FromArgb(0, 120, 215),
            Padding   = new Padding(8, 8, 8, 8)
        };

        btnRefresh     = MakeBtn("🔄 Refrescar",              0,   110);
        btnCheckConn   = MakeBtn("🔌 Verificar Conexión",    120,  170);
        btnSendInstana = MakeBtn("📤 Enviar a Instana",       300,  160);
        btnAddTest     = MakeBtn("➕ Agregar Error",           470,  140);
        btnAutoMonitor = MakeBtn("▶ Iniciar Monitor Auto",    620,  200);

        panelTop.Controls.AddRange(new Control[]
            { btnRefresh, btnCheckConn, btnSendInstana, btnAddTest, btnAutoMonitor });

        // ── Split container ───────────────────────────────────────────────
        splitMain = new SplitContainer
        {
            Dock             = DockStyle.Fill,
            Orientation      = Orientation.Horizontal,
            SplitterDistance = 400
        };

        dataGridErrors = new DataGridView
        {
            Dock                = DockStyle.Fill,
            ReadOnly            = true,
            AllowUserToAddRows  = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor     = Color.White,
            BorderStyle         = BorderStyle.None,
            RowHeadersVisible   = false,
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(240, 248, 255)
            }
        };
        splitMain.Panel1.Controls.Add(dataGridErrors);

        txtLog = new RichTextBox
        {
            Dock        = DockStyle.Fill,
            ReadOnly    = true,
            BackColor   = Color.FromArgb(20, 20, 20),
            ForeColor   = Color.LimeGreen,
            Font        = new Font("Consolas", 9f),
            BorderStyle = BorderStyle.None
        };
        splitMain.Panel2.Controls.Add(txtLog);

        // ── Compose ───────────────────────────────────────────────────────
        this.Controls.Add(splitMain);
        this.Controls.Add(panelTop);
        this.Controls.Add(panelStatus);

        // ── Wire events ───────────────────────────────────────────────────
        this.Load              += MainForm_Load;
        btnRefresh.Click       += btnRefresh_Click;
        btnCheckConn.Click     += btnCheckConn_Click;
        btnSendInstana.Click   += btnSendInstana_Click;
        btnAddTest.Click       += btnAddTest_Click;
        btnAutoMonitor.Click   += btnAutoMonitor_Click;
    }

    private static Button MakeBtn(string text, int left, int width) => new Button
    {
        Text      = text,
        Left      = left,
        Top       = 4,
        Height    = 30,
        Width     = width,
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(0, 90, 170),
        ForeColor = Color.White,
        Cursor    = Cursors.Hand,
        Font      = new Font("Segoe UI", 8.5f)
    };
}
