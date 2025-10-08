using BingoStockManagement.Entities;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Services.Implementation;

public class StockOutServices
{
    private static DatabaseConnection connection = DatabaseConnection.Instance;
    public static async Task<int> Add(StockOut entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "INSERT INTO tbStockOut (product_code, quantity, stock_out_date, is_spoiled) VALUES (@code, @qty, @date, @isSpoiled);";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@code", SqliteType.Integer).Value = entity.ProductCode;
                cmd.Parameters.Add("@qty", SqliteType.Real).Value = entity.Quantity;
                cmd.Parameters.Add("@date", SqliteType.Text).Value = entity.StockOutDate;
                cmd.Parameters.Add("@isSpoiled", SqliteType.Integer).Value = entity.IsSpoiled ? 1 : 0;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to add stock out");
                }

            }
        }
    }

    public async static Task<IEnumerable<StockOut>> GetAllStockOutByProductCodeAndDate(int productCode, DateTime date)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"
                SELECT 
                    id,
                    quantity,
                    stock_out_date,
                    is_spoiled,
                    last_update
                FROM tbStockOut
                WHERE
                    product_code = @code
                    AND date(stock_out_date) = @date
                ";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("code", SqliteType.Integer).Value = productCode;
                cmd.Parameters.Add("date", SqliteType.Text).Value = date.ToString("yyyy-MM-dd");
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error fetching stock out for product!");
                }
                var list = new List<StockOut>();
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(reader.ToStockOut());
                    }
                }
                reader?.Close();
                return list;
            }
        }
    }
    public async static Task<bool> Update(StockOut entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"UPDATE tbStockOut 
                            SET 
                                quantity = @qty,
                                is_spoiled = @isSpoiled
                            WHERE 
                                id = @id;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@id", SqliteType.Integer).Value = entity.ID;

                cmd.Parameters.Add("@qty", SqliteType.Real).Value = entity.Quantity;
                cmd.Parameters.Add("@isSpoiled", SqliteType.Integer).Value = entity.IsSpoiled ? 1 : 0;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to update stockOut");
                }

            }
        }
    }


}
