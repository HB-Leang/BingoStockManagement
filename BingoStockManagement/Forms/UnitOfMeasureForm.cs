using BingoStockManagement.Entities;
using BingoStockManagement.Manager;
using BingoStockManagement.Services.Implementation;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BingoStockManagement.Forms;


public partial class UnitOfMeasureForm : Form
{
    private static UnitOfMeasureForm openForm = null;
    private static DatabaseConnection connection = DatabaseConnection.Instance;
    public static UnitOfMeasureForm GetInstance()
    {
        if (openForm == null || openForm.IsDisposed)
        {
            openForm = new UnitOfMeasureForm();
            openForm.FormClosed += (s, e) => openForm = null;
        }
        return openForm;
    }
    public UnitOfMeasureForm()
    {
        InitializeComponent();
        this.MaximizeBox = false;
        LoadUOMs().Wait();

        btnInsert.Click += DoClickInsertUom;
        btnUpdate.Click += DoClickUpdateUom;
        btnClear.Click += (_, _) => ClearInput();

        lstUom.SelectedIndexChanged += DoOnListSelectChange;
    }

    private void DoClickUpdateUom(object? sender, EventArgs e)
    {
        try
        {
            if (!ValidateInput()) return;

            if (lstUom.SelectedItem == null)
            {
                MessageBox.Show("Please select a UOM to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedUom = lstUom.SelectedItem as UOM;

            selectedUom!.Name = txt_name.Text.Trim();
            UomServices.Update(selectedUom).Wait();
            LoadUOMs().Wait();


        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating UOM: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoClickInsertUom(object? sender, EventArgs e)
    {
        try
        {
            if(!ValidateInput()) return;

            UOM uom = new UOM             {
                Name = txt_name.Text.Trim()
            };
            UomServices.Add(uom).Wait();
            LoadUOMs().Wait();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding UOM: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoOnListSelectChange(object? sender, EventArgs e)
    {
        if (lstUom.SelectedItem == null) return;
        btnInsert.Enabled = false;
        var seletedItem = lstUom.SelectedItem as UOM;
        txt_name.Text = seletedItem!.Name;

    }

    private async Task LoadUOMs()
    {
        try
        {
            lstUom.DataSource = null;
            var result = await UomServices.GetAll();

            lstUom.DataSource = result.ToList();
            lstUom.DisplayMember = "Name";
            lstUom.ValueMember = "ID";
            lstUom.ClearSelected();
            ClearInput();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading UOMs: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txt_name.Text))
        {
            MessageBox.Show("Please enter a valid UOM name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }


    private void ClearInput()
    {
        txt_name.Text = "";
        lstUom.ClearSelected();
        btnInsert.Enabled = true;
    }
}
