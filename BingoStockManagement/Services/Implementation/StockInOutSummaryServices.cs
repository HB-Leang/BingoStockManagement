using BingoStockManagement.Entities;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Services.Implementation;

public class StockInOutSummaryServices
{
    private static DatabaseConnection connection = DatabaseConnection.Instance;

    public async static Task<IEnumerable<StockInOutSummary>> GetAllStockInSummaryByDay(DateTime date)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"
                SELECT 
                    p.product_code, 
                    p.name AS product_name,
                    p.image_url AS product_image,
                    u.name AS uom_name, 
                    COALESCE(SUM(si.quantity), 0) AS total_stockin
                FROM tbProduct p
                LEFT JOIN tbUom u ON p.uom_id = u.uom_id
                LEFT JOIN tbStockIn si ON p.product_code = si.product_code
                AND date(si.stock_in_date) = @date
                WHERE p.stopped_use = 0 
                GROUP BY p.product_code, p.name, u.name
                ORDER BY p.product_code
                ";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("date", SqliteType.Text).Value = date.ToString("yyyy-MM-dd");
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error fetching stock in summary!");
                }
                var list = new List<StockInOutSummary>();
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(reader.ToStockInSummary());
                    }
                }
                reader?.Close();
                return list;
            }
        }
    }

    public async static Task<IEnumerable<StockInOutSummary>> GetAllStockOutSummaryByDay(DateTime date)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"
                SELECT 
                    p.product_code, 
                    p.name AS product_name,
                    p.image_url AS product_image,
                    u.name AS uom_name, 
                    COALESCE(SUM(CASE WHEN so.is_spoiled = 0 THEN so.quantity ELSE 0 END), 0) AS total_stockout,
                    COALESCE(SUM(CASE WHEN so.is_spoiled = 1 THEN so.quantity ELSE 0 END), 0) AS total_spoiled
                FROM tbProduct p
                LEFT JOIN tbUom u ON p.uom_id = u.uom_id
                LEFT JOIN tbStockOut so ON p.product_code = so.product_code
                AND date(so.stock_out_date) = @date
                WHERE p.stopped_use = 0 
                GROUP BY p.product_code, p.name, u.name
                ORDER BY p.product_code
                ";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("date", SqliteType.Text).Value = date.ToString("yyyy-MM-dd");
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error fetching stock out summary!");
                }
                var list = new List<StockInOutSummary>();
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(reader.ToStockOutSummary());
                    }
                }
                reader?.Close();
                return list;
            }
        }
    }
}
