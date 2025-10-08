using BingoStockManagement.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Services;

public static class IDataRecordExtension
{
    private static string FormatNumber(decimal value) =>
        value % 1 == 0 ? value.ToString("N0") : value.ToString("N2");
    public static UOM ToUOM(this IDataRecord record)
    {
        int index = record.GetOrdinal("uom_id");
        int id = record.GetInt32(index);

        index = record.GetOrdinal("name");
        string name = record.GetString(index);

        return new UOM { ID = id, Name = name };
    }

    public static Product ToProduct(this IDataRecord record)
    {
        int index = record.GetOrdinal("product_code");
        int code = record.GetInt32(index);
        index = record.GetOrdinal("name");
        string name = record.GetString(index);
        index = record.GetOrdinal("image_url");
        byte[]? imageUrl = record[index] is DBNull ? null : (byte[])record[index];
        index = record.GetOrdinal("uom_id");
        int uomId = record.GetInt32(index);
        index = record.GetOrdinal("stopped_use");
        bool stoppedUse = record.GetInt32(index) == 1 ? true : false;
        index = record.GetOrdinal("min_stock_level");
        decimal minStockLevel = record.GetDecimal(index);
        return new Product { Code = code, Name = name, ImageUrl = imageUrl, UomID = uomId, StoppedUse = stoppedUse, MinStockLevel = minStockLevel };
    }

    public static ProductStockSummary ToProductStockSummary(this IDataRecord record)
    {
        int index = record.GetOrdinal("product_code");
        int code = record.GetInt32(index); 
        index = record.GetOrdinal("name");
        string? name = record.GetString(index);
        index = record.GetOrdinal("uom");
        string? uom = record.GetString(index);
        index = record.GetOrdinal("total_stockin");
        decimal totalStockIn = record.GetDecimal(index); 
        index = record.GetOrdinal("total_stockout");
        decimal totalStockOut = record.GetDecimal(index); 
        index = record.GetOrdinal("total_spoiled");
        decimal totalSpoiled = record.GetDecimal(index); 
        index = record.GetOrdinal("remain_stock");
        decimal remainStock = record.GetDecimal(index); 
        index = record.GetOrdinal("is_low_stock");
        int isLowStock = record.GetInt32(index);

        return new ProductStockSummary
        {
            Code = code,
            Name = name,
            Uom = uom,
            TotalStockIn = FormatNumber(totalStockIn),
            TotalStockOut = FormatNumber(totalStockOut),
            TotalSpoiled = FormatNumber(totalSpoiled),
            RemainStock = FormatNumber(remainStock),
            IsLowStock = isLowStock,
        };
    }
    public static ProductStockSummary ToSearchProductStockSummary(this IDataRecord record)
    {
        int index = record.GetOrdinal("product_code");
        int code = record.GetInt32(index);
        index = record.GetOrdinal("name");
        string? name = record.GetString(index);
        index = record.GetOrdinal("uom");
        string? uom = record.GetString(index);
        index = record.GetOrdinal("total_stockin");
        decimal totalStockIn = record.GetDecimal(index);
        index = record.GetOrdinal("total_stockout");
        decimal totalStockOut = record.GetDecimal(index);
        index = record.GetOrdinal("total_spoiled");
        decimal totalSpoiled = record.GetDecimal(index);

        return new ProductStockSummary
        {
            Code = code,
            Name = name,
            Uom = uom,
            TotalStockIn = FormatNumber(totalStockIn),
            TotalStockOut = FormatNumber(totalStockOut),
            TotalSpoiled = FormatNumber(totalSpoiled)
        };
    }

    public static StockInOutSummary ToStockInSummary(this IDataRecord record)
    {

        int index = record.GetOrdinal("product_code");
        int productCode = record.GetInt32(index);
        index = record.GetOrdinal("product_name");
        string productName = record.GetString(index);
        index = record.GetOrdinal("uom_name");
        string uom = record.GetString(index);
        index = record.GetOrdinal("total_stockin");
        decimal quantity = record.GetDecimal(index);
        index = record.GetOrdinal("product_image");
        byte[]? productImage = record[index] is DBNull ? null : (byte[])record[index];



        return new StockInOutSummary
        {
            ProductCode = productCode,
            ProductName = productName,
            ProductImage = productImage,
            Quantity = FormatNumber(quantity),
            Uom = uom,
        };
    }

    public static StockInOutSummary ToStockOutSummary(this IDataRecord record)
    {

        int index = record.GetOrdinal("product_code");
        int productCode = record.GetInt32(index);
        index = record.GetOrdinal("product_name");
        string productName = record.GetString(index);
        index = record.GetOrdinal("uom_name");
        string uom = record.GetString(index);
        index = record.GetOrdinal("total_stockout");
        decimal quantity = record.GetDecimal(index);
        index = record.GetOrdinal("total_spoiled");
        decimal total_spoiled = record.GetDecimal(index);
        index = record.GetOrdinal("product_image");
        byte[]? productImage = record[index] is DBNull ? null : (byte[])record[index];



        return new StockInOutSummary
        {
            ProductCode = productCode,
            ProductName = productName,
            ProductImage = productImage,
            Quantity = FormatNumber(quantity),
            TotalSpoiled = FormatNumber(total_spoiled),
            Uom = uom,
        };
    }

    public static StockIn ToStockIn(this IDataRecord record)
    {
        int index = record.GetOrdinal("id");
        int id = record.GetInt32(index);
        index = record.GetOrdinal("quantity");
        decimal quantity = record.GetDecimal(index);
        index = record.GetOrdinal("stock_in_date");
        string stockInDate = DateTime.Parse(record.GetString(index)).ToString("dd-MM-yyyy HH:mm");
        index = record.GetOrdinal("last_update");

        string lastUpdate = record.IsDBNull(index) ? "-" : DateTime.Parse(record.GetString(index)).ToString("dd-MM-yyyy HH:mm"); ;
        return new StockIn
        {
            ID = id,
            Quantity = quantity,
            StockInDate = stockInDate,
            LastUpdate = lastUpdate,
        };
    }

    public static StockOut ToStockOut(this IDataRecord record)
    {
        int index = record.GetOrdinal("id");
        int id = record.GetInt32(index);
        index = record.GetOrdinal("quantity");
        decimal quantity = record.GetDecimal(index);
        index = record.GetOrdinal("is_spoiled");
        bool isSpoiled = record.GetInt32(index) == 1 ? true : false;
        index = record.GetOrdinal("stock_out_date");
        string stockOutDate = DateTime.Parse(record.GetString(index)).ToString("dd-MM-yyyy HH:mm");
        index = record.GetOrdinal("last_update");

        string lastUpdate = record.IsDBNull(index) ? "-" : DateTime.Parse(record.GetString(index)).ToString("dd-MM-yyyy HH:mm"); ;
        return new StockOut
        {
            ID = id,
            Quantity = quantity,
            StockOutDate = stockOutDate,
            IsSpoiled = isSpoiled,
            LastUpdate = lastUpdate,
        };
    }

}


