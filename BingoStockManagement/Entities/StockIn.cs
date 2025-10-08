using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Entities;

public class StockIn
{
    public int ID { get; set; }
    public int ProductCode { get; set; }
    public decimal Quantity { get; set; }
    public string? StockInDate { get; set; }
    public string? LastUpdate { get; set; }
}
