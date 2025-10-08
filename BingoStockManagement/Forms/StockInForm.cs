using BingoStockManagement.Entities;
using BingoStockManagement.Forms;
using BingoStockManagement.Helper;
using BingoStockManagement.Services.Implementation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Timer = System.Windows.Forms.Timer;


namespace BingoStockManagement;

public partial class StockInForm : Form
{
    private IEnumerable<StockInOutSummary> listSummary = Program.listSummary;
    private Dictionary<int, StockInOutSummary>? _productLookup = Program._productLookup;

    private Timer debounceTimer;
    private const int DebounceInterval = 300; // milliseconds

    private int rightClickProductCode = 0;
    private string uom_name = "";
    private string product_name = "";
    public StockInForm()
    {
        InitializeComponent();
        this.MaximizeBox = false;
        this.AutoScaleMode = AutoScaleMode.Dpi;
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgvStockIn,
            new object[] { true });

        this.VisibleChanged += async (s, e) =>
        {
            if (this.Visible)
            {
                await LoadStockInSummary(DateTime.Today);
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

        dgvStockIn.CellClick += DoOnDataGridCellClick;

        dtStockIn.CloseUp += DoOnDateTimeCloseUp;

        dgvStockIn.MouseDown += DoOnDataGridMouseDown;

        mnuQuickEdit.Click += DoOnMnuQuickEditClick;

        cboProduct.SelectionChangeCommitted += DoOnCboProductSelectionChangeCommit;

        cboProduct.Leave += DoOnCboLeave;
    }

    private void DoOnMnuQuickEditClick(object? sender, EventArgs e)
    {
        using (var flyout = new StockInEditFlyout(rightClickProductCode, dtStockIn.Value, product_name, uom_name))
        {
            flyout.ShowDialog(this);
        }

        LoadStockInSummary(dtStockIn.Value).Wait();
    }

    private void DoOnDataGridMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && dgvStockIn.HitTest(e.X, e.Y).RowIndex >= 0)
        {
            rightClickProductCode = (int)dgvStockIn.Rows[dgvStockIn.HitTest(e.X, e.Y).RowIndex].Cells["ProductCode"].Value!;
            product_name = dgvStockIn.Rows[dgvStockIn.HitTest(e.X, e.Y).RowIndex].Cells["ProductName"].Value.ToString()!;
            uom_name = dgvStockIn.Rows[dgvStockIn.HitTest(e.X, e.Y).RowIndex].Cells["Uom"].Value.ToString()!;
            contextMenuStrip1.Show(dgvStockIn, e.Location);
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
            dgvStockIn.DataSource = listSummary; // Show all
        }
        else
        {
            var filteredList = listSummary
                .Where(p => p.ProductCode.ToString().Contains(searchText))
                .ToList();
            dgvStockIn.DataSource = filteredList;
        }
        dgvStockIn.Columns.Remove("TotalSpoiled");
    }

    private void DoOnDataGridCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if(dgvStockIn.CurrentRow == null || e.RowIndex < 0) return;

        var selectedRow = dgvStockIn.CurrentRow;

        var imgBytes = selectedRow.Cells["ProductImage"].Value as byte[];
        Helpers.LoadImageToPictureBox(imgBytes, picBoxProduct);
        btnInsert.Enabled = false;
    }

    private void DoOnClickInsert(object? sender, EventArgs e)
    {
        try
        {
            if (!IsValidInput()) return;
            StockIn stockIn = new StockIn
            {
                ProductCode = (int)cboProduct.SelectedValue!,
                Quantity = decimal.Parse(txtQty.Text.Trim()),
                StockInDate = dtStockIn.Value.ToString("yyyy-MM-dd HH:mm:ss")
            };

            StockInServices.Add(stockIn).Wait();
            LoadStockInSummary(dtStockIn.Value).Wait();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding Product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        if(dtStockIn.Value > DateTime.Now)
        {

            MessageBox.Show("Date is in the future!", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ClearForm(clearDate: true);
            return;
        }

        try
        {
            LoadStockInSummary(dtStockIn.Value).Wait();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading stockIn summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

    private async Task LoadStockInSummary(DateTime date)
    {
        try
        {
            listSummary = await StockInOutSummaryServices.GetAllStockInSummaryByDay(date);
            dgvStockIn.DataSource = listSummary;

            dgvStockIn.Columns.Remove("TotalSpoiled");

        } catch( Exception ex)
        {
            MessageBox.Show($"Error loading stockIn summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetDataGridStyle()
    {
        dgvStockIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvStockIn.Columns["ProductImage"].Visible = false;
        dgvStockIn.Columns["DisplayComboBox"].Visible = false;

        dgvStockIn.Columns["ProductCode"].FillWeight = 10;
        dgvStockIn.Columns["ProductCode"].HeaderText = "Code";
        dgvStockIn.Columns["ProductCode"].DefaultCellStyle.Font = new Font("Khmer OS Siemreap", 14);

        dgvStockIn.Columns["ProductName"].FillWeight = 40;
        dgvStockIn.Columns["ProductName"].HeaderText = "ឈ្មោះ";


        dgvStockIn.Columns["Quantity"].FillWeight = 33;
        dgvStockIn.Columns["Quantity"].HeaderText = "ស្ដុកចូល";

        dgvStockIn.Columns["Uom"].FillWeight = 17;
        dgvStockIn.Columns["Uom"].HeaderText = "ខ្នាត";

        
        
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
        dgvStockIn.ClearSelection();
        dgvStockIn.CurrentCell = null;
        if(clearDate) dtStockIn.Value = DateTime.Now;
        cboProduct.SelectedIndex = -1;
        txtQty.Text = "";
        txtLabelTag.Text = "";
        txtSearch.Text = "";
        picBoxProduct.Image?.Dispose();
        picBoxProduct.Image = null;
        btnInsert.Enabled = true;
    }
}
