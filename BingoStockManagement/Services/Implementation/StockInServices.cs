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

public class StockInServices
{
    private static DatabaseConnection connection = DatabaseConnection.Instance;
    public static async Task<int> Add(StockIn entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "INSERT INTO tbStockIn (product_code, quantity, stock_in_date) VALUES (@code, @qty, @date);";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@code", SqliteType.Integer).Value = entity.ProductCode;
                cmd.Parameters.Add("@qty", SqliteType.Real).Value = entity.Quantity;
                cmd.Parameters.Add("@date", SqliteType.Text).Value = entity.StockInDate;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to add stock in");
                }

            }
        }
    }

    public async static Task<IEnumerable<StockIn>> GetAllStockInByProductCodeAndDate(int productCode, DateTime date)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"
                SELECT 
                    id,
                    quantity,
                    stock_in_date,
                    last_update
                FROM tbStockIn
                WHERE
                    product_code = @code
                    AND date(stock_in_date) = @date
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
                    throw new Exception($"Error fetching stock in for product!");
                }
                var list = new List<StockIn>();
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(reader.ToStockIn());
                    }
                }
                reader?.Close();
                return list;
            }
        }
    }
    public async static Task<bool> Update(StockIn entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"UPDATE tbStockIn 
                            SET 
                                quantity = @qty
                            WHERE 
                                id = @id;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@id", SqliteType.Integer).Value = entity.ID;

                cmd.Parameters.Add("@qty", SqliteType.Real).Value = entity.Quantity;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to update stockIn");
                }

            }
        }
    }
}
