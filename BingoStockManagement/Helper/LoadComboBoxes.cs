using BingoStockManagement.Entities;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Helper;

public class LoadComboBoxes
{
    private static readonly DatabaseConnection connection = DatabaseConnection.Instance;

    public async static Task LoadUOMCombo(ComboBox comboBox)
    {
        using (var conn = connection.GetConnection())
        {
            conn.Open();
            string query = "SELECT * FROM tbUom;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    var uomList = new List<UOM>();
                    while (await reader.ReadAsync())
                    {
                        uomList.Add(new UOM
                        {
                            ID = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                    comboBox.DataSource = uomList;
                    comboBox.DisplayMember = "Name";
                    comboBox.ValueMember = "ID";
                    comboBox.SelectedIndex = -1; // No selection by default
                }
            }
        }
    }

    public async static Task LoadProductCombo(ComboBox comboBox)
    {
        using (var conn = connection.GetConnection())
        {
            conn.Open();
            string query = "SELECT product_code, name, image_url FROM tbProduct WHERE stopped_use = 0 ORDER BY product_code;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    var productList = new List<Product>();
                    while (await reader.ReadAsync())
                    {
                        productList.Add(new Product
                        {
                            Code = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ImageUrl = reader.IsDBNull(2) ? null : (byte[])reader[2]
                            
                        });
                    }
                    comboBox.DataSource = null; // Clear existing binding
                    comboBox.DataSource = productList;
                    comboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
                    
                    comboBox.DisplayMember = "Display";
                    comboBox.ValueMember = "Code";
                    comboBox.SelectedIndex = -1;
                    comboBox.MaxDropDownItems = 8;
                }
            }
        }
    }

    public async static Task LoadProductComboFromList(ComboBox comboBox, IEnumerable<StockInOutSummary> products)
    {
        await Task.Run(() =>
        {
            comboBox.Invoke(new Action(() =>
            {
                comboBox.DataSource = null; // Clear existing binding
                comboBox.BindingContext = new BindingContext();
                comboBox.DataSource = products;
                
                
                comboBox.DisplayMember = "DisplayComboBox";
                comboBox.ValueMember = "ProductCode";
                comboBox.SelectedIndex = -1;
                comboBox.IntegralHeight = false;   // 🔑 allow MaxDropDownItems to work
                comboBox.MaxDropDownItems = 8;

                comboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            }));
        });
    }

}
