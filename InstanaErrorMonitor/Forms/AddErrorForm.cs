using InstanaErrorMonitor.Models;

namespace InstanaErrorMonitor.Forms;

public class AddErrorForm : Form
{
    public ErrorRecord? NewError { get; private set; }

    private TextBox  txtCodigo      = null!;
    private TextBox  txtBanRed      = null!;
    private TextBox  txtDescripcion = null!;
    private ComboBox cmbEstado      = null!;
    private Button   btnOk          = null!;
    private Button   btnCancel      = null!;

    public AddErrorForm() => InitializeForm();

    private void InitializeForm()
    {
        this.Text            = "Agregar Error de Prueba";
        this.Size            = new Size(480, 310);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition   = FormStartPosition.CenterParent;
        this.MaximizeBox     = false;
        this.MinimizeBox     = false;
        this.Font            = new Font("Segoe UI", 9f);

        const int LX = 20, IX = 170, IW = 270;

        Label L(string t, int y) => new Label { Text = t, Left = LX, Top = y + 3, AutoSize = true };
        TextBox T(int y)         => new TextBox { Left = IX, Top = y, Width = IW };

        var lblCodigo      = L("CODIGOBANCO:",   20);  txtCodigo      = T(20);
        var lblBanRed      = L("CCODIGOBANRED:", 60);  txtBanRed      = T(60);
        var lblDescripcion = L("DESCRIPCION:",  100);  txtDescripcion = T(100);
        var lblEstado      = L("ESTADOBA:",     140);

        cmbEstado = new ComboBox
        {
            Left          = IX, Top = 140, Width = 100,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbEstado.Items.AddRange(new[] { "OK", "ERR", "NA" });
        cmbEstado.SelectedIndex = 1; // ERR por defecto

        btnOk = new Button
        {
            Text         = "Insertar",
            Left         = 280, Top = 220, Width = 80,
            BackColor    = Color.FromArgb(0, 120, 215),
            ForeColor    = Color.White,
            FlatStyle    = FlatStyle.Flat,
            DialogResult = DialogResult.None
        };
        btnOk.Click += BtnOk_Click;

        btnCancel = new Button
        {
            Text         = "Cancelar",
            Left         = 370, Top = 220, Width = 80,
            DialogResult = DialogResult.Cancel
        };

        this.Controls.AddRange(new Control[]
        {
            lblCodigo, txtCodigo,
            lblBanRed, txtBanRed,
            lblDescripcion, txtDescripcion,
            lblEstado, cmbEstado,
            btnOk, btnCancel
        });

        this.AcceptButton = btnOk;
        this.CancelButton = btnCancel;
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCodigo.Text))
        {
            MessageBox.Show("El campo CODIGOBANCO es requerido.", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NewError = new ErrorRecord
        {
            CodigoBanco   = txtCodigo.Text.Trim(),
            CCodigoBanRed = txtBanRed.Text.Trim(),
            Descripcion   = txtDescripcion.Text.Trim(),
            EstadoBa      = cmbEstado.SelectedItem?.ToString() ?? "ERR"
        };

        this.DialogResult = DialogResult.OK;
        this.Close();
    }
}
