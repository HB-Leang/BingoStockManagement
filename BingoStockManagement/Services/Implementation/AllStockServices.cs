using BingoStockManagement.Entities;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Services.Implementation;

public class AllStockServices
{
    private static DatabaseConnection connection = DatabaseConnection.Instance;
    public static int lowStockProducts = 0;
    public async static Task<IEnumerable<ProductStockSummary>> GetAllStockSummary(string criteria = "")
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "SELECT * FROM vw_product_stock_summary " + criteria;
            using (var cmd = new SqliteCommand(query, conn))
            {
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error fetching product stock summary!");
                }
                var list = new List<ProductStockSummary>();
                lowStockProducts = 0;
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        if (reader.GetInt32(reader.GetOrdinal("is_low_stock")) == 1)
                        {
                            lowStockProducts++;
                        }
                        list.Add(reader.ToProductStockSummary());
                    }
                }
                reader?.Close();
                return list;
            }
        }
    }
    public async static Task<decimal> GetCurrentProductRemainStock(int productCode)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"
                SELECT remain_stock FROM vw_product_stock_summary WHERE product_code = @code
                ";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("code", SqliteType.Integer).Value = productCode;
                object? result = null;
                try
                {
                    result = await cmd.ExecuteScalarAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error fetching remain stock for product!");
                }
                if (result != null && decimal.TryParse(result.ToString(), out decimal remainStock))
                {
                    return remainStock;
                }
                return 0;
            }
        }
    }

    public async static Task<IEnumerable<ProductStockSummary>> GetAllStockSummaryByDateRange(DateTime startDate, DateTime endDate)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"
                    WITH filtered_stockin AS (
                    SELECT 
                        product_code, 
                        SUM(quantity) AS stockin_sum
                    FROM tbStockIn
                    WHERE stock_in_date >= @startDate AND stock_in_date < @endDate
                    GROUP BY product_code
                    ),
                    filtered_stockout AS (
                        SELECT 
                            product_code, 
                            SUM(CASE WHEN is_spoiled = 0 THEN quantity ELSE 0 END) AS stockout_sum,
                            SUM(CASE WHEN is_spoiled = 1 THEN quantity ELSE 0 END) AS spoiled_sum
                        FROM tbStockOut
                        WHERE stock_out_date >= @startDate AND stock_out_date < @endDate
                        GROUP BY product_code
                    )
                    SELECT 
                        p.product_code,
                        p.name,
                        u.name AS uom,
                        COALESCE(fsi.stockin_sum, 0) AS total_stockin,
                        COALESCE(fso.stockout_sum, 0) AS total_stockout,
                        COALESCE(fso.spoiled_sum, 0) AS total_spoiled
                    FROM tbProduct p
                    LEFT JOIN tbUom u ON p.uom_id = u.uom_id
                    LEFT JOIN filtered_stockin fsi ON p.product_code = fsi.product_code
                    LEFT JOIN filtered_stockout fso ON p.product_code = fso.product_code
                    WHERE p.stopped_use = 0
                    ORDER BY p.product_code;
                    ";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("startDate", SqliteType.Text).Value = startDate.ToString("yyyy-MM-dd");
                cmd.Parameters.Add("endDate", SqliteType.Text).Value = endDate.AddDays(1).ToString("yyyy-MM-dd");
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error fetching product stock summary in date range!");
                }
                var list = new List<ProductStockSummary>();
                lowStockProducts = 0;
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        
                        list.Add(reader.ToSearchProductStockSummary());
                    }
                }
                reader?.Close();
                return list;
            }
        }
    }
    private static string FormatNumber(decimal number)
    {
        if (number >= 1000000)
            return (number / 1000000).ToString("0.######") + "M";
        else if (number >= 1000)
            return (number / 1000).ToString("0.##") + "K";
        return number.ToString();
    }
}
