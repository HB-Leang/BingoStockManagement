using BingoStockManagement.Entities;
using BingoStockManagement.Services.Implementation;
using Microsoft.Data.Sqlite;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BingoStockManagement.Forms;

public partial class StockInEditFlyout : Form
{
    private int _productCode;
    private DateTime _stockInDate;
    private decimal oldValue = 0;
    private bool isUpdating = false;
    public StockInEditFlyout(int productCode, DateTime stockInDate, string product_name, string uom)
    {
        InitializeComponent();
        _productCode = productCode;
        _stockInDate = stockInDate;

        this.AutoScaleMode = AutoScaleMode.Dpi;
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgvStockIn,
            new object[] { true });

        txtName.Text = product_name;
        txtCode.Text = productCode.ToString();
        txtLabelTag.Text = uom;

        LoadStockInData().Wait();

        SetDataGridStyle();

        dgvStockIn.CellBeginEdit += dgvStockIn_CellBeginEdit;
        dgvStockIn.EditingControlShowing += dgvStockIn_EditingControlShowing;
        dgvStockIn.CellValidating += dgvStockIn_CellValidating;
        dgvStockIn.CellValueChanged += dgvStockIn_CellValueChanged;
    }

    private void dgvStockIn_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (e.ColumnIndex == dgvStockIn.Columns["Quantity"].Index && e.RowIndex >= 0)
        {
            oldValue = (decimal)dgvStockIn.Rows[e.RowIndex].Cells["Quantity"].Value;
        }
    }

    // Block non-numeric input during edit
    private void dgvStockIn_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (dgvStockIn.CurrentCell.ColumnIndex == dgvStockIn.Columns["Quantity"].Index)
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
    private void dgvStockIn_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex == dgvStockIn.Columns["Quantity"].Index)
        {
            if (!decimal.TryParse(e.FormattedValue.ToString(), out decimal qty) || qty < 0 || qty > 1000000)
            {
                e.Cancel = true;
                MessageBox.Show("Quantity must be 0-1000000 (numeric only). Edit canceled.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvStockIn.Rows[e.RowIndex].ErrorText = "Invalid quantity";
            }
            else
            {
                dgvStockIn.Rows[e.RowIndex].ErrorText = string.Empty;
            }
        }
    }

    // Auto-save on valid change
    private void dgvStockIn_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex == dgvStockIn.Columns["Quantity"].Index && e.RowIndex >= 0 && !isUpdating)
        {
            int id = (int)dgvStockIn.Rows[e.RowIndex].Cells["ID"].Value;
            decimal newQty = (decimal)dgvStockIn.Rows[e.RowIndex].Cells["Quantity"].Value;
            decimal remain_stock = AllStockServices.GetCurrentProductRemainStock(_productCode).Result;
            if (remain_stock + (newQty - oldValue) < 0)
            {
                MessageBox.Show($"Quantity change exceeds current remain stock {remain_stock}. Edit canceled.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isUpdating = true;
                dgvStockIn.Rows[e.RowIndex].Cells["Quantity"].Value = oldValue;
                isUpdating = false;
                return;
            }

            StockInServices.Update(new StockIn()
            {
                ID = id,
                Quantity = newQty,
            }).Wait();
            
            LoadStockInData().Wait();
        }
    }
    private void SetDataGridStyle()
    {
        dgvStockIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvStockIn.Columns["ProductCode"].Visible = false;

        dgvStockIn.Columns["ID"].FillWeight = 15;
        dgvStockIn.Columns["ID"].ReadOnly = true;

        dgvStockIn.Columns["Quantity"].FillWeight = 25;
        dgvStockIn.Columns["Quantity"].HeaderText = "ចំនួនស្ដុកចូល";
        dgvStockIn.Columns["Quantity"].ReadOnly = false;

        dgvStockIn.Columns["StockInDate"].FillWeight = 30;
        dgvStockIn.Columns["StockInDate"].HeaderText = "ថ្ងៃចូល";
        dgvStockIn.Columns["StockInDate"].ReadOnly = true;

        dgvStockIn.Columns["LastUpdate"].FillWeight = 30;
        dgvStockIn.Columns["LastUpdate"].HeaderText = "ថ្ងៃអាប់ដេត";
        dgvStockIn.Columns["LastUpdate"].ReadOnly = true;

    }
    private async Task LoadStockInData()
    {
        try
        {
            var list = await StockInServices.GetAllStockInByProductCodeAndDate(_productCode, _stockInDate);
            dgvStockIn.DataSource = list;
            dgvStockIn.ClearSelection();
            dgvStockIn.CurrentCell = null;

        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading stockIn summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
