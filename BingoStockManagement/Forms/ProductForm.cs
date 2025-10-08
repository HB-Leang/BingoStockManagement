using BingoStockManagement.Entities;
using BingoStockManagement.Helper;
using BingoStockManagement.Services.Implementation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BingoStockManagement.Forms;

public partial class ProductForm : Form
{
    private static ProductForm openForm = null;

    public static ProductForm GetInstance()
    {
        if (openForm == null || openForm.IsDisposed)
        {
            openForm = new ProductForm();
            openForm.FormClosed += (s, e) => openForm = null;
        }
        return openForm;
    }
    public ProductForm()
    {
        InitializeComponent();
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.MaximizeBox = false;
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgvProducts,
            new object[] { true });

        btnInsert.Click += DoClickInsertProduct;
        btnUpdate.Click += DoClickUpdateProduct;
        btnClear.Click += (_, _) => ClearInput();

        dgvProducts.CellClick += DoOnDataGridClick;
        picBoxProduct.Click += DoClickPicBoxProduct;
        dgvProducts.RowPrePaint += DoOnDataGridProductRowPrePaint;
        LoadComboBoxes.LoadUOMCombo(cboUOM).Wait();
        LoadProducts().Wait();
        SetDataGridStyle();
        this.Shown += (s, e) =>
        {
            ClearInput();
        };

        this.FormClosed += (s, e) => openForm.Dispose();




    }

    private void SetDataGridStyle()
    {
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvProducts.Columns["StoppedUse"].Visible = false;
        dgvProducts.Columns["ImageUrl"].Visible = false;

        dgvProducts.Columns["Code"].FillWeight = 10;  // smaller width
        dgvProducts.Columns["ProductName"].FillWeight = 55;  // wider column
        dgvProducts.Columns["ProductName"].HeaderText = "ឈ្មោះ";
        dgvProducts.Columns["Uom"].FillWeight = 20;
        dgvProducts.Columns["Uom"].HeaderText = "ខ្នាត";
        dgvProducts.Columns["MinStockLevel"].FillWeight = 15;
        dgvProducts.Columns["MinStockLevel"].HeaderText = "កម្រិតទាប";
    }

    private void DoOnDataGridProductRowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem != null)
        {
            var productView = dgvProducts.Rows[e.RowIndex].DataBoundItem as dynamic;
            if (productView != null && productView.StoppedUse != null && productView.StoppedUse == true)
            {
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.Salmon;
            }
            else
            {
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = SystemColors.Window;
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            }
        }
    }

    private void DoClickUpdateProduct(object? sender, EventArgs e)
    {
        try
        {
            if (!ValidateInput()) return;

            if (dgvProducts.CurrentRow == null || dgvProducts.CurrentCell == null)
            {
                MessageBox.Show("Please select a product to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvProducts.CurrentRow;
            var productCode = selectedRow.Cells["Code"].Value.ToString();

            if (string.IsNullOrEmpty(productCode))
            {
                MessageBox.Show("Invalid product selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Product product = new Product
            {
                Code = int.Parse(productCode),
                Name = txtName.Text.Trim(),
                UomID = (cboUOM.SelectedItem as UOM)!.ID,
                MinStockLevel = numUDLowStock.Value,
                StoppedUse = chkStoppedUse.Checked,
                ImageUrl = Helpers.ImageToByteArray(picBoxProduct.Image),
            };

            ProductServices.Update(product).Wait();
            LoadProducts().Wait();

        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating UOM: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoOnDataGridClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (dgvProducts.CurrentRow == null || e.RowIndex < 0) return;

        var selectedRow = dgvProducts.CurrentRow;

        txtName.Text = selectedRow.Cells["ProductName"].Value.ToString();
        var uomName = selectedRow.Cells["Uom"].Value.ToString();
        cboUOM.SelectedIndex = cboUOM.FindStringExact(uomName);
        numUDLowStock.Value = Convert.ToDecimal(selectedRow.Cells["MinStockLevel"].Value);
        chkStoppedUse.Checked = Convert.ToBoolean(selectedRow.Cells["StoppedUse"].Value);
        var imgBytes = selectedRow.Cells["ImageUrl"].Value as byte[];
        Helpers.LoadImageToPictureBox(imgBytes, picBoxProduct);
        btnInsert.Enabled = false;
    }

    private void DoClickInsertProduct(object? sender, EventArgs e)
    {
        try
        {
            if (!ValidateInput()) return;
            byte[]? imgBytes = Helpers.ImageToByteArray(picBoxProduct.Image);
            Product product = new Product
            {
                Name = txtName.Text.Trim(),
                UomID = (cboUOM.SelectedItem as UOM)!.ID,
                MinStockLevel = numUDLowStock.Value,
                StoppedUse = chkStoppedUse.Checked,
                ImageUrl = imgBytes
            };

            ProductServices.Add(product).Wait();
            LoadProducts().Wait();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding Product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoClickPicBoxProduct(object? sender, EventArgs e)
    {
        using (OpenFileDialog ofd = new OpenFileDialog())
        {
            ofd.Title = "Select an Image";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picBoxProduct.Image = Image.FromFile(ofd.FileName);
                //using(System.Drawing.Image image = System.Drawing.Image.FromFile(ofd.FileName))
                //{
                //    picBoxProduct.Image = image;
                //}

            }
        }
    }

    private async Task LoadProducts()
    {
        try
        {
            //var stopwatch = Stopwatch.StartNew();
            var products = await ProductServices.GetAll();
            var uoms = UomServices.GetAll().Result.ToDictionary(u => u.ID, u => u.Name);
            var productViews = products.Select(p => new
            {
                p.Code,
                ProductName = p.Name,
                Uom = uoms.ContainsKey(p.UomID) ? uoms[p.UomID] : "Unknown",
                MinStockLevel = p.MinStockLevel,
                StoppedUse = p.StoppedUse,
                ImageUrl = p.ImageUrl
            }).ToList();
            dgvProducts.DataSource = productViews;

            //dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            //dgvProducts.Columns["StoppedUse"].Visible = false;
            //dgvProducts.Columns["ImageUrl"].Visible = false;

            //dgvProducts.Columns["Code"].FillWeight = 15;  // smaller width
            //dgvProducts.Columns["ProductName"].FillWeight = 60;  // wider column
            //dgvProducts.Columns["ProductName"].HeaderText = "ឈ្មោះ";
            //dgvProducts.Columns["Uom"].FillWeight = 25;
            //dgvProducts.Columns["Uom"].HeaderText = "ខ្នាត";

            ClearInput();
            //stopwatch.Stop();
            //txtSearch.Text = $"Product Management (Query: {stopwatch.ElapsedMilliseconds:F2}ms)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #region [Functions]
    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Please enter a valid Product name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if( cboUOM.SelectedIndex == -1)
        {
            MessageBox.Show("Please select a valid UOM.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if( numUDLowStock.Value < 0)
        {
            MessageBox.Show("Minimum stock level cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if(numUDLowStock.Value > 1000000)
        {
            MessageBox.Show("Minimum stock level is too high.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }


    private void ClearInput()
    {
        txtName.Text = "";
        cboUOM.SelectedIndex = -1;
        chkStoppedUse.Checked = false;
        numUDLowStock.Value = 0;
        picBoxProduct.Image?.Dispose();
        picBoxProduct.Image = null;
        dgvProducts.ClearSelection();
        dgvProducts.CurrentCell = null;
        btnInsert.Enabled = true;
    }
    #endregion
}
