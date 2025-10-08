using BingoStockManagement.Entities;
using BingoStockManagement.Helper;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Services.Implementation;

public class ProductServices : ICRUDServices<Product, int>
{
    private static DatabaseConnection connection = DatabaseConnection.Instance;
    public async static Task<int> Add(Product entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "INSERT INTO tbProduct (name, uom_id, min_stock_level, stopped_use, image_url) VALUES (@name, @uom, @minStock, @stoppedUse, @image);";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@name", SqliteType.Text).Value = entity.Name;
                cmd.Parameters.Add("@uom", SqliteType.Integer).Value = entity.UomID;
                cmd.Parameters.Add("@stoppedUse", SqliteType.Integer).Value = entity.StoppedUse ? 1 : 0;
                cmd.Parameters.Add("@minStock", SqliteType.Real).Value = entity.MinStockLevel;
                cmd.Parameters.Add("@image", SqliteType.Blob).Value = (object)entity.ImageUrl ?? DBNull.Value;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected;
                }
                catch (SqliteException sqlEx) when (sqlEx.SqliteErrorCode == 19) // Constraint violation
                {
                    throw new Exception("Product with the same code already exists.");
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to add product");
                }

            }
        }
    }

    public static Task<bool> Delete(int id)
    {
        throw new NotImplementedException();
    }

    public async static Task<IEnumerable<Product>> GetAll()
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "SELECT * FROM tbProduct;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error loading products!");
                }
                var products = new List<Product>();
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        products.Add(reader.ToProduct());
                    }
                }
                reader?.Close();
                return products;
            }
        }
    }

    public async static Task<Product> GetById(int code)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "SELECT * FROM tbProduct WHERE product_code = @code";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("code", SqliteType.Integer).Value = code;
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error loading products!");
                }
                Product? result = null;
                if (reader != null && reader.HasRows)
                {
                    if (await reader.ReadAsync() == true)
                    {
                        result = reader.ToProduct();
                    }
                }
                reader?.Close();
                return result;
            }
        }
    }

    public static Task<IEnumerable<Product>> GetByName(string name)
    {
        throw new NotImplementedException();
    }

    public async static Task<bool> Update(Product entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"UPDATE tbProduct 
                            SET 
                                name = @name, 
                                uom_id = @uom, 
                                min_stock_level = @minStock,
                                stopped_use = @stoppedUse, 
                                image_url = @image
                            WHERE 
                                product_code = @code;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@name", SqliteType.Text).Value = entity.Name;
                cmd.Parameters.Add("@uom", SqliteType.Integer).Value = entity.UomID;
                cmd.Parameters.Add("@minStock", SqliteType.Real).Value = entity.MinStockLevel;
                cmd.Parameters.Add("@stoppedUse", SqliteType.Integer).Value = entity.StoppedUse ? 1 : 0;
                cmd.Parameters.Add("@image", SqliteType.Blob).Value = (object)entity.ImageUrl ?? DBNull.Value;

                cmd.Parameters.Add("@code", SqliteType.Integer).Value = entity.Code;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to update product");
                }

            }
        }
    }
}
