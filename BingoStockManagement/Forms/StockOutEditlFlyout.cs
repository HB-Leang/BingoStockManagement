using BingoStockManagement.Entities;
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

namespace BingoStockManagement.Forms;

public partial class StockOutEditlFlyout : Form
{
    private int _productCode;
    private DateTime _stockInDate;

    private decimal oldValue = 0;
    private bool isSpoiled = false;
    private bool isUpdating = false;
    private IEnumerable<StockOut> listStockOut = default!;
    public StockOutEditlFlyout(int productCode, DateTime stockInDate, string product_name, string uom)
    {
        InitializeComponent();
        _productCode = productCode;
        _stockInDate = stockInDate;

        this.AutoScaleMode = AutoScaleMode.Dpi;
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgvStockOut,
            new object[] { true });

        txtName.Text = product_name;
        txtCode.Text = productCode.ToString();
        txtLabelTag.Text = uom;

        LoadStockOutData().Wait();

        SetDataGridStyle();

        chkIsSpoiled.CheckStateChanged += DoOnCheckShowSpoiledChanged;

        dgvStockOut.CellBeginEdit += dgvStockOut_CellBeginEdit;
        dgvStockOut.CurrentCellDirtyStateChanged += dgvStockOut_CurrentCellDirtyStateChanged;
        dgvStockOut.EditingControlShowing += dgvStockOut_EditingControlShowing;
        dgvStockOut.CellValidating += dgvStockOut_CellValidating;
        dgvStockOut.CellValueChanged += dgvStockOut_CellValueChanged;
       
    }

    private void DoOnCheckShowSpoiledChanged(object? sender, EventArgs e)
    {
        try
        {
            if (!chkIsSpoiled.Checked)
            {
                dgvStockOut.DataSource = listStockOut;
                return;
            }


            var filterList = listStockOut.Where(p => p.IsSpoiled == true).ToList();
            dgvStockOut.DataSource = filterList;


        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading stock out: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvStockOut_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvStockOut.CurrentCell.ColumnIndex == dgvStockOut.Columns["IsSpoiled"].Index && dgvStockOut.IsCurrentCellDirty)
        {
            dgvStockOut.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    private void dgvStockOut_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (e.ColumnIndex == dgvStockOut.Columns["Quantity"].Index && e.RowIndex >= 0)
        {
            oldValue = (decimal)dgvStockOut.Rows[e.RowIndex].Cells["Quantity"].Value;
            isSpoiled = (bool)dgvStockOut.Rows[e.RowIndex].Cells["IsSpoiled"].Value;
        }
    }

    // Block non-numeric input during edit
    private void dgvStockOut_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (dgvStockOut.CurrentCell.ColumnIndex == dgvStockOut.Columns["Quantity"].Index)
        {
            var textBox = e.Control as TextBox;
            if (textBox != null)
            {
                textBox.KeyPress += (s, ev) => {
                    if (!char.IsDigit(ev.KeyChar) && ev.KeyChar != '.' && ev.KeyChar != (char)Keys.Back)
                    {
                        ev.Handled = true;
                    }
                    if (ev.KeyChar == '.' && textBox.Text.Contains(".")) ev.Handled = true;
                };
            }
        }
    }

    // Validate on cell exit
    private void dgvStockOut_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex == dgvStockOut.Columns["Quantity"].Index)
        {
            if (!decimal.TryParse(e.FormattedValue.ToString(), out decimal qty) || qty < 0 || qty > 1000000)
            {
                e.Cancel = true;
                MessageBox.Show("Quantity must be 0-1000000 (numeric only). Edit canceled.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvStockOut.Rows[e.RowIndex].ErrorText = "Invalid quantity";
            }
            else
            {
                dgvStockOut.Rows[e.RowIndex].ErrorText = string.Empty;
            }
        }
    }

    // Auto-save on valid change
    private void dgvStockOut_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 && !isUpdating) return;

        int id = (int)dgvStockOut.Rows[e.RowIndex].Cells["ID"].Value;
        decimal newQty = (decimal)dgvStockOut.Rows[e.RowIndex].Cells["Quantity"].Value;
        bool isSpoiled = (bool)dgvStockOut.Rows[e.RowIndex].Cells["IsSpoiled"].Value;

        if (e.ColumnIndex == dgvStockOut.Columns["Quantity"].Index && e.RowIndex >= 0)
        {  
            decimal remain_stock = AllStockServices.GetCurrentProductRemainStock(_productCode).Result;
            if (remain_stock - (newQty - oldValue) < 0)
            {
                MessageBox.Show($"Quantity change exceeds current remain stock {remain_stock}. Edit canceled.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isUpdating = true;
                dgvStockOut.NotifyCurrentCellDirty(false);
                dgvStockOut.Rows[e.RowIndex].Cells["Quantity"].Value = oldValue;
                isUpdating = false;
                return;
            }
        }

        StockOutServices.Update(new StockOut()
        {
            ID = id,
            Quantity = newQty,
            IsSpoiled = isSpoiled
        }).Wait();

        LoadStockOutData().Wait();
    }
    private void SetDataGridStyle()
    {
        dgvStockOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvStockOut.Columns["ProductCode"].Visible = false;

        dgvStockOut.Columns["ID"].FillWeight = 15;
        dgvStockOut.Columns["ID"].ReadOnly = true;

        dgvStockOut.Columns["Quantity"].FillWeight = 25;
        dgvStockOut.Columns["Quantity"].HeaderText = "ចំនួនស្ដុកចេញ";
        dgvStockOut.Columns["Quantity"].ReadOnly = false;

        dgvStockOut.Columns["StockOutDate"].FillWeight = 25;
        dgvStockOut.Columns["StockOutDate"].HeaderText = "ថ្ងៃចេញ";
        dgvStockOut.Columns["StockOutDate"].ReadOnly = true;

        dgvStockOut.Columns["LastUpdate"].FillWeight = 25;
        dgvStockOut.Columns["LastUpdate"].HeaderText = "ថ្ងៃអាប់ដេត";
        dgvStockOut.Columns["LastUpdate"].ReadOnly = true;

        dgvStockOut.Columns["IsSpoiled"].FillWeight = 10;
        dgvStockOut.Columns["IsSpoiled"].HeaderText = "ជាស្ដុកខូច";

    }
    private async Task LoadStockOutData()
    {
        try
        {
            listStockOut = await StockOutServices.GetAllStockOutByProductCodeAndDate(_productCode, _stockInDate);
            dgvStockOut.DataSource = listStockOut;

            dgvStockOut.ClearSelection();
            dgvStockOut.CurrentCell = null;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading stockOut: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}