using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Entities;

public class StockOutSummary
{
    public int ProductCode { get; set; }
    public string? ProductName { get; set; }
    public byte[]? ProductImage { get; set; }
    public string? Quantity { get; set; }
    public string? Uom { get; set; }

    public string DisplayComboBox => $"{ProductCode} - {ProductName}";
}
