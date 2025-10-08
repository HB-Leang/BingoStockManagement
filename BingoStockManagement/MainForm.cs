using BingoStockManagement.Forms;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Windows.Forms;

namespace BingoStockManagement;

public partial class MainForm : Form
{
    private readonly Dictionary<Type, Form> _formCache = new();
    private int attemptCount = 0;
    private int archieveAttemptCount = 0;

    public MainForm()
    {
        InitializeComponent();
        this.MaximizeBox = false;
        this.AutoScaleMode = AutoScaleMode.Dpi;
        btnAllStock.Click += (s, e) =>
        {
            ShowFormInPanel<AllStockForm>();
        };
        btnStockIn.Click += (s, e) =>
        {
            ShowFormInPanel<StockInForm>();
        };
        btnStockOut.Click += (s, e) =>
        {
            ShowFormInPanel<StockOutForm>();
        };
        btnSearchStock.Click += (s, e) =>
        {
            ShowFormInPanel<SearchStockForm>();
        };
        menu_product.Click += DoOnMenuProductClick;
        menu_uom.Click += DoOnMenuUOMClick;
        menuStrip1.Enabled = true;

        this.FormClosed += (s, e) =>
        {
            Application.Exit();
        };

        //toolStripMenuItem1.Click += DoOnMenuClick;
    }

    private void DoOnMenuClick(object? sender, EventArgs e)
    {
        toolStripMenuItem1.HideDropDown();
        if (attemptCount < 3)
        {
            string text = ShowInputMessageBox("Action locked", "Input your password :");
            if (text == null)
            {
                return;
            }
            if (text.Trim() != "admin123")
            {
                attemptCount++;
                MessageBox.Show($"Incorrect password. {3 - attemptCount} attempts remaining.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (attemptCount == 3)
                {
                    MessageBox.Show($"Maximum attempt reached!", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    toolStripMenuItem1.Enabled = false; // Ensure it's disabled after max attempts
                }
                return;
            }
            // Reset attempt count and enable MenuStrip if password is correct
            attemptCount = 0;
            toolStripMenuItem1.ShowDropDown();
            toolStripMenuItem1.Enabled = true;
        }
    }

    

    private void DoOnMenuUOMClick(object? sender, EventArgs e)
    {
        UnitOfMeasureForm frm = UnitOfMeasureForm.GetInstance();
        frm.BringToFront();
        frm.Show();
    }

    private void DoOnMenuProductClick(object? sender, EventArgs e)
    {
        ProductForm frm = ProductForm.GetInstance();
        frm.BringToFront();
        frm.Show();
    }


    

    private void ShowFormInPanel<T>() where T : Form, new()
    {
        // If form not in cache OR disposed, create it
        if (!_formCache.ContainsKey(typeof(T)) || _formCache[typeof(T)].IsDisposed)
        {
            T frm = new T();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill; // make it fit the panel
            panel3.Controls.Add(frm);
            _formCache[typeof(T)] = frm;
        }

        // Hide all forms in the panel
        foreach (Control ctrl in panel3.Controls)
            ctrl.Visible = false;

        // Show the selected one
        Form formToShow = _formCache[typeof(T)];
        formToShow.Visible = true;
        formToShow.BringToFront();
    }

    public static string ShowInputMessageBox(string title, string promptText, string defaultValue = "", string labelOk = "OK")
    {
        Form form = new Form();
        Label label = new Label();
        TextBox textBox = new TextBox();
        Button buttonOk = new Button();
        Button buttonCancel = new Button();

        form.Text = title;
        label.Text = promptText;
        textBox.Text = defaultValue;

        buttonOk.Text = labelOk;
        buttonCancel.Text = "Cancel";

        buttonOk.DialogResult = DialogResult.OK;
        buttonCancel.DialogResult = DialogResult.Cancel;

        label.SetBounds(9, 20, 372, 13);
        label.Font = new Font("Khmer OS Siemreap", 14, FontStyle.Regular);

        textBox.SetBounds(12, 56, 372, 20);
        textBox.Font = new Font("Khmer OS Siemreap", 14, FontStyle.Regular);
        textBox.PasswordChar = '*';

        buttonOk.SetBounds(203, 120, 90, 33);
        buttonOk.Font = new Font("Khmer OS Siemreap", 14, FontStyle.Regular);

        buttonCancel.SetBounds(299, 120, 90, 33);
        buttonCancel.Font = new Font("Khmer OS Siemreap", 14, FontStyle.Regular);

        label.AutoSize = true;
        textBox.Anchor = textBox.Anchor | AnchorStyles.Right;
        buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        form.ClientSize = new System.Drawing.Size(396, 160);
        form.Controls.AddRange(new Control[] { label, textBox, buttonOk, buttonCancel });
        form.ClientSize = new System.Drawing.Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.StartPosition = FormStartPosition.CenterParent;
        form.MinimizeBox = false;
        form.MaximizeBox = false;
        form.AcceptButton = buttonOk;
        form.CancelButton = buttonCancel;

        return form.ShowDialog() == DialogResult.OK ? textBox.Text : null;
    }

   
    
}
