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

using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Drawing;
using System.IO;
using QuestPDF.Elements.Text;
using System.Globalization;

namespace BingoStockManagement;

public partial class SearchStockForm : Form
{
    private IEnumerable<ProductStockSummary> listSummary = default!;
    public SearchStockForm()
    {
        InitializeComponent();
        this.AutoScaleMode = AutoScaleMode.Dpi;
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgvProductStockSummary,
            new object[] { true });

        dtStartDate.MaxDate = DateTime.Today;
        dtEndDate.MaxDate = DateTime.Today;

        btnSearch.Click += DoOnSearchClck;
        btnExport.Click += DoOnExportClick;

        this.VisibleChanged += async (s, e) =>
        {
            if (this.Visible)
            {
                dtStartDate.Value = DateTime.Now.AddDays(-7).Date;
                dtEndDate.Value = DateTime.Now.Date;
                await LoadProductStockSummary();
                ClearForm();
                SetDataGridStyle();
            }
        };
    }

    private void DoOnExportClick(object? sender, EventArgs e)
    {
        if(dgvProductStockSummary.Rows.Count == 0)
        {
            MessageBox.Show("No data to export", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using SaveFileDialog sfd = new()
        {
            Filter = "PDF (*.pdf)|*.pdf",
            Title = "Save an PDF File",
            FileName = $"ទិន្នន័យស្ដុកសង្ខេប {dtStartDate.Value:dd_MM_yyyy} - {dtEndDate.Value:dd_MM_yyyy}.pdf",
        };
        { 
            bool errorMessage = false;
            bool isFirstPage = true;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.Trim() == string.Empty)
                {
                    MessageBox.Show("Invalid file name", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                   

                    string khmerFontName = "Khmer OS Siemreap";

                    var document = Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Margin(1f, Unit.Centimetre);
                            page.Size(PageSizes.A4);

                            page.Content()
                                .PaddingVertical(10)
                                .Column(col =>
                                {

                                    col.Item()
                                        .Text("ទិន្នន័យស្ដុកសង្ខេប")
                                        .FontSize(20)
                                        .FontColor(Colors.Black)
                                        .FontFamily(khmerFontName)
                                        .Bold()
                                        .AlignCenter();

                                    col.Item()
                                        .PaddingBottom(10)
                                        .Text($"ចាប់ពីថ្ងៃទី {dtStartDate.Value:dd/MM/yyyy} ដល់ {dtEndDate.Value:dd/MM/yyyy}")
                                        .FontSize(16)
                                        .FontFamily(khmerFontName)
                                        .AlignCenter();

                                    col.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.ConstantColumn(50);  // Code
                                            columns.RelativeColumn(2);   // Name
                                            columns.RelativeColumn();    // Unit
                                            columns.RelativeColumn();    // Price
                                            columns.RelativeColumn();    // Quantity
                                            columns.RelativeColumn();    // Extra
                                        });

                                        table.Header(header =>
                                        {
                                            foreach (DataGridViewColumn colHeader in dgvProductStockSummary.Columns)
                                            {
                                                header.Cell()
                                                    .Border(1)
                                                    .Padding(5)
                                                    .Text(colHeader.HeaderText)
                                                    .FontFamily(khmerFontName)
                                                    .Bold()
                                                    .FontSize(12);
                                            }
                                        });

                                        // Add table rows
                                        foreach (DataGridViewRow row in dgvProductStockSummary.Rows)
                                        {
                                            if (row.IsNewRow) continue;
                                            for (int i = 0; i < 6; i++) // Ensure exactly 6 cells per row
                                            {
                                                var cellValue = i < row.Cells.Count ? row.Cells[i].Value?.ToString() ?? "" : "";
                                                table.Cell().Border(1)
                                                        .Padding(5)
                                                        .AlignLeft()
                                                        .Text(cellValue)
                                                            .FontFamily(khmerFontName)
                                                            .FontSize(12);
                                            }
                                        }
                                    });
                                });

                            page.Footer()
                                .AlignCenter()
                                .Text(text =>
                                {
                                    text.CurrentPageNumber();
                                    text.Span(" / ");
                                    text.TotalPages();
                                });
                        });
                    });

                    document.GeneratePdf(sfd.FileName);


                }
                catch (Exception ex)
                {
                    errorMessage = true;
                    MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
                if (!errorMessage)
                {
                    MessageBox.Show("Data exported successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }

    private void DoOnSearchClck(object? sender, EventArgs e)
    {
        if(dtEndDate.Value < dtStartDate.Value)
        {
            MessageBox.Show("Invalid date range", "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LoadProductStockSummary().Wait();
        
    }

    private async Task LoadProductStockSummary()
    {
        try
        {

            listSummary = await AllStockServices.GetAllStockSummaryByDateRange(dtStartDate.Value, dtEndDate.Value);

            dgvProductStockSummary.DataSource = listSummary;


            dgvProductStockSummary.Columns.Remove("RemainStock");
            dgvProductStockSummary.Columns.Remove("IsLowStock");

            ClearForm();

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
    private void SetDataGridStyle()
    {
        dgvProductStockSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvProductStockSummary.Columns["Code"].FillWeight = 10;

        dgvProductStockSummary.Columns["Name"].FillWeight = 30;
        dgvProductStockSummary.Columns["Name"].HeaderText = "ឈ្មោះ";


        dgvProductStockSummary.Columns["Uom"].FillWeight = 15;
        dgvProductStockSummary.Columns["Uom"].HeaderText = "ខ្នាត";

        dgvProductStockSummary.Columns["TotalStockIn"].FillWeight = 15;
        dgvProductStockSummary.Columns["TotalStockIn"].HeaderText = "ស្ដុកចូល";

        dgvProductStockSummary.Columns["TotalStockOut"].FillWeight = 15;
        dgvProductStockSummary.Columns["TotalStockOut"].HeaderText = "ស្ដុកចេញ";

        dgvProductStockSummary.Columns["TotalSpoiled"].FillWeight = 15;
        dgvProductStockSummary.Columns["TotalSpoiled"].HeaderText = "ស្ដុកខូច";

    }
}
