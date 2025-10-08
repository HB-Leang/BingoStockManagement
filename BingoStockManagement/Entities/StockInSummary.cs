using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BingoStockManagement.Entities;

public class StockInOutSummary
{
    public int ProductCode { get; set; }
    public string? ProductName { get; set; }
    public byte[]? ProductImage { get; set; }
    public string? Quantity { get; set; }
    public string? TotalSpoiled { get; set; }
    public string? Uom { get; set; }

    public string DisplayComboBox => $"{ProductCode} - {ProductName}";
    //public DateTime StockInDate { get; set; }
}
