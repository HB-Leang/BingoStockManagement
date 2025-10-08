using BingoStockManagement.Entities;
using BingoStockManagement.Forms;
using BingoStockManagement.Helper;
using BingoStockManagement.Services.Implementation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace BingoStockManagement;

public partial class StockOutForm : Form
{
    private IEnumerable<StockInOutSummary> listSummary = Program.listSummary;
    private Dictionary<int, StockInOutSummary>? _productLookup = Program._productLookup;

    private Timer debounceTimer;
    private const int DebounceInterval = 300; // milliseconds

    private int rightClickProductCode = 0;
    private string uom_name = "";
    private string product_name = "";

    public StockOutForm()
    {
        InitializeComponent();
        this.MaximizeBox = false;
        this.AutoScaleMode = AutoScaleMode.Dpi;
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgvStockOut,
            new object[] { true });

        this.VisibleChanged += async (s, e) =>
        {
            if (this.Visible)
            {
                await LoadStockOutSummary(DateTime.Today);
                await LoadComboBoxes.LoadProductComboFromList(cboProduct, listSummary);
                ClearForm(clearDate: true);
                SetDataGridStyle();
            }
        };

        debounceTimer = new Timer
        {
            Interval = DebounceInterval
        };
        debounceTimer.Tick += DebounceTimer_Tick;

        btnClear.Click += (_, _) => ClearForm();

        btnInsert.Click += DoOnClickInsert;

        txtSearch.TextChanged += DoOnSearchTextChanged;

        dgvStockOut.CellClick += DoOnDataGridCellClick;

        dtStockIn.CloseUp += DoOnDateTimeCloseUp;

        dgvStockOut.MouseDown += DoOnDataGridMouseDown;

        mnuQuickEdit.Click += DoOnMnuQuickEditClick;

        cboProduct.SelectionChangeCommitted += DoOnCboProductSelectionChangeCommit;

        cboProduct.Leave += DoOnCboLeave;
    }

    private void DoOnMnuQuickEditClick(object? sender, EventArgs e)
    {
        using (var flyout = new StockOutEditlFlyout(rightClickProductCode, dtStockIn.Value, product_name, uom_name))
        {
            flyout.ShowDialog(this);
        }

        LoadStockOutSummary(dtStockIn.Value).Wait();
    }

    private void DoOnDataGridMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && dgvStockOut.HitTest(e.X, e.Y).RowIndex >= 0)
        {
            rightClickProductCode = (int)dgvStockOut.Rows[dgvStockOut.HitTest(e.X, e.Y).RowIndex].Cells["ProductCode"].Value!;
            product_name = dgvStockOut.Rows[dgvStockOut.HitTest(e.X, e.Y).RowIndex].Cells["ProductName"].Value.ToString()!;
            uom_name = dgvStockOut.Rows[dgvStockOut.HitTest(e.X, e.Y).RowIndex].Cells["Uom"].Value.ToString()!;
            contextMenuStrip1.Show(dgvStockOut, e.Location);
        }
    }

    private void DoOnSearchTextChanged(object? sender, EventArgs e)
    {
        debounceTimer.Stop();
        debounceTimer.Start();
    }

    private void DebounceTimer_Tick(object? sender, EventArgs e)
    {
        debounceTimer.Stop();

        string searchText = txtSearch.Text.Trim().ToLower();


        if (string.IsNullOrEmpty(searchText))
        {
            dgvStockOut.DataSource = listSummary; // Show all
        }
        else
        {
            var filteredList = listSummary
                .Where(p => p.ProductCode.ToString().Contains(searchText))
                .ToList();
            dgvStockOut.DataSource = filteredList;
        }
    }

    private void DoOnDataGridCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (dgvStockOut.CurrentRow == null || e.RowIndex < 0) return;

        var selectedRow = dgvStockOut.CurrentRow;

        var imgBytes = selectedRow.Cells["ProductImage"].Value as byte[];
        Helpers.LoadImageToPictureBox(imgBytes, picBoxProduct);
        btnInsert.Enabled = false;
    }

    private void DoOnClickInsert(object? sender, EventArgs e)
    {
        try
        {
            if (!IsValidInput()) return;

            int productCode = (int)cboProduct.SelectedValue!;
            decimal requestedQty = decimal.Parse(txtQty.Text.Trim());

            var remain_stock = AllStockServices.GetCurrentProductRemainStock(productCode).Result;

            if(requestedQty > remain_stock)
            {
                MessageBox.Show($"Insufficient stock. Current available stock is {remain_stock} {txtLabelTag.Text}.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StockOut stockOut = new StockOut
            {
                ProductCode = productCode,
                Quantity = requestedQty,
                StockOutDate = dtStockIn.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                IsSpoiled = chkIsSpoiled.Checked
            };

            StockOutServices.Add(stockOut).Wait();
            LoadStockOutSummary(dtStockIn.Value).Wait();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding Stock Out: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoOnCboLeave(object? sender, EventArgs e)
    {
        if (cboProduct.SelectedIndex == -1 && !string.IsNullOrWhiteSpace(cboProduct.Text))
        {
            if (_productLookup == null)
                _productLookup = listSummary.ToDictionary(x => x.ProductCode, x => x);
            string[] productText = cboProduct.Text.Split("-");
            if (productText.Length == 0) return;

            if (!int.TryParse(productText[0].Trim(), out int productCode))
            {
                cboProduct.SelectedIndex = -1;
                return;
            }

            StockInOutSummary? match = null;

            // Try dictionary first
            if (!_productLookup.TryGetValue(productCode, out match))
            {
                // Fallback to scanning listSummary
                match = listSummary.FirstOrDefault(x => x.ProductCode == productCode);

                if (match != null)
                {
                    // Add to dictionary for future fast lookup
                    _productLookup[productCode] = match;
                }
            }

            if (match != null)
            {
                // Select by ValueMember to avoid reference issues
                cboProduct.SelectedValue = match.ProductCode;

                // Manually update UI
                DoOnCboProductSelectionChangeCommit(cboProduct, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "No matching product found. Please choose again.",
                    "Selection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cboProduct.SelectedIndex = -1;
                cboProduct.Focus();
            }
        }
    }

    private void DoOnDateTimeCloseUp(object? sender, EventArgs e)
    {
        if (dtStockIn.Value > DateTime.Now)
        {

            MessageBox.Show("Date is in the future!", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ClearForm(clearDate: true);
            return;
        }

        try
        {
            LoadStockOutSummary(dtStockIn.Value).Wait();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading stockOut summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void DoOnCboProductSelectionChangeCommit(object? sender, EventArgs e)
    {

        if (cboProduct.SelectedItem is StockInOutSummary selectedProduct)
        {
            txtLabelTag.Text = selectedProduct.Uom;
            Helpers.LoadImageToPictureBox(selectedProduct.ProductImage, picBoxProduct);
        }
    }

    private async Task LoadStockOutSummary(DateTime date)
    {
        try
        {
            listSummary = await StockInOutSummaryServices.GetAllStockOutSummaryByDay(date);
            dgvStockOut.DataSource = listSummary;

        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading stockIn summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetDataGridStyle()
    {
        dgvStockOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvStockOut.Columns["ProductImage"].Visible = false;
        dgvStockOut.Columns["DisplayComboBox"].Visible = false;

        dgvStockOut.Columns["ProductCode"].FillWeight = 7;
        dgvStockOut.Columns["ProductCode"].HeaderText = "Code";
        dgvStockOut.Columns["ProductCode"].DefaultCellStyle.Font = new Font("Khmer OS Siemreap", 14);

        dgvStockOut.Columns["ProductName"].FillWeight = 38;
        dgvStockOut.Columns["ProductName"].HeaderText = "ឈ្មោះ";


        dgvStockOut.Columns["Quantity"].FillWeight = 22;
        dgvStockOut.Columns["Quantity"].HeaderText = "ស្ដុកចេញ";


        dgvStockOut.Columns["TotalSpoiled"].FillWeight = 22;
        dgvStockOut.Columns["TotalSpoiled"].HeaderText = "ស្ដុកខូច";

        dgvStockOut.Columns["Uom"].FillWeight = 11;
        dgvStockOut.Columns["Uom"].HeaderText = "ខ្នាត";


    }

    private bool IsValidInput()
    {
        if (cboProduct.SelectedIndex == -1)
        {

            MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (!decimal.TryParse(txtQty.Text.Trim(), out _) || decimal.Parse(txtQty.Text.Trim()) <= 0)
        {
            MessageBox.Show("Stock in quantity must be number and greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }
    private void ClearForm(bool clearDate = false)
    {
        dgvStockOut.ClearSelection();
        dgvStockOut.CurrentCell = null;
        if (clearDate) dtStockIn.Value = DateTime.Now;
        cboProduct.SelectedIndex = -1;
        txtQty.Text = "";
        txtLabelTag.Text = "";
        txtSearch.Text = "";
        chkIsSpoiled.Checked = false;
        picBoxProduct.Image?.Dispose();
        picBoxProduct.Image = null;
        btnInsert.Enabled = true;
    }

}
