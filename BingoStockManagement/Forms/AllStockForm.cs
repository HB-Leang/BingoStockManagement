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

namespace BingoStockManagement;

public partial class AllStockForm : Form
{
    private string[] numberColumnNames = ["TotalStockIn", "TotalStockOut", "TotalSpoiled", "RemainStock"];

    private IEnumerable<ProductStockSummary> listSummary = default!;
    public AllStockForm()
    {
        InitializeComponent();
        this.MaximizeBox = false;
        this.AutoScaleMode = AutoScaleMode.Dpi;
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgvProductStockSummary,
            new object[] { true });

        chkLowStockProduct.CheckStateChanged += DoOnCheckLowStockChanged;
        //dgvProductStockSummary.CellFormatting += DoOnCellFormatDataGridProductSummary;

        this.VisibleChanged += async (s, e) =>
        {
            if (this.Visible)
            {
                await LoadProductStockSummary();
                ClearForm();
                SetDataGridStyle();
            }
        };
        //LoadProductStockSummary().Wait();

        //this.Shown += (s, e) =>
        //{
        //    dgvProductStockSummary.ClearSelection();
        //    dgvProductStockSummary.CurrentCell = null;
        //    SetDataGridStyle();
        //};

    }

    private void DoOnCellFormatDataGridProductSummary(object? sender, DataGridViewCellFormattingEventArgs e)
    {

        if (numberColumnNames.Contains(dgvProductStockSummary.Columns[e.ColumnIndex].Name) && e.Value is decimal dec)
        {
            e.Value = dec % 1 == 0 ? dec.ToString("N0") : dec.ToString("N2");
            e.FormattingApplied = true;
        }
    }

    private void DoOnCheckLowStockChanged(object? sender, EventArgs e)
    {
        try
        {
            if (!chkLowStockProduct.Checked)
            {
                dgvProductStockSummary.DataSource = listSummary;
                ClearForm();
                return;
            }


            var filterList = listSummary.Where(p => p.IsLowStock == 1).ToList();
            dgvProductStockSummary.DataSource = filterList;
            ClearForm();

        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading product stock summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetDataGridStyle()
    {
        dgvProductStockSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvProductStockSummary.Columns["IsLowStock"].Visible = false;


        dgvProductStockSummary.Columns["Code"].FillWeight = 6;

        dgvProductStockSummary.Columns["Name"].FillWeight = 23;
        dgvProductStockSummary.Columns["Name"].HeaderText = "ឈ្មោះ";


        dgvProductStockSummary.Columns["Uom"].FillWeight = 10;
        dgvProductStockSummary.Columns["Uom"].HeaderText = "ខ្នាត";

        dgvProductStockSummary.Columns["TotalStockIn"].FillWeight = 15;
        dgvProductStockSummary.Columns["TotalStockIn"].HeaderText = "ស្ដុកចូល";

        dgvProductStockSummary.Columns["TotalStockOut"].FillWeight = 15;
        dgvProductStockSummary.Columns["TotalStockOut"].HeaderText = "ស្ដុកចេញ";

        dgvProductStockSummary.Columns["TotalSpoiled"].FillWeight = 15;
        dgvProductStockSummary.Columns["TotalSpoiled"].HeaderText = "ស្ដុកខូច";

        dgvProductStockSummary.Columns["RemainStock"].FillWeight = 16;
        dgvProductStockSummary.Columns["RemainStock"].HeaderText = "ស្ដុកនៅសល់";
    }

    private async Task LoadProductStockSummary()
    {
        try
        {
            listSummary = await AllStockServices.GetAllStockSummary();

            dgvProductStockSummary.DataSource = listSummary;
            int lowStockCount = AllStockServices.lowStockProducts;
            txtLowStockCount.ForeColor = lowStockCount > 0 ? Color.Red : Color.Gray;
            txtLowStockCount.Text = lowStockCount.ToString();


        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading product stock summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        dgvProductStockSummary.ClearSelection();
        dgvProductStockSummary.CurrentCell = null;
    }

    private void chkLowStockProduct_CheckedChanged(object sender, EventArgs e)
    {

    }
}
