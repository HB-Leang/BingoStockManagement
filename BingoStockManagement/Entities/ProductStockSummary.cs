using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Entities;

public class ProductStockSummary
{
    public int Code { get; set; }
    public string? Name { get; set; }
    public string? Uom { get; set; }
    public string? TotalStockIn { get; set; }
    public string? TotalStockOut { get; set; }
    public string? TotalSpoiled { get; set; }
    public string? RemainStock { get; set; }
    public int IsLowStock { get; set; }
}
