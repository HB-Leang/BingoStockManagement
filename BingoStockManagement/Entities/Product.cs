using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Entities;

public class Product
{
    public int Code { get; set; }
    public string? Name { get; set; }
    public byte[]? ImageUrl { get; set; }
    public int UomID { get; set; }
    public bool StoppedUse { get; set; }

    public decimal MinStockLevel { get; set; }

    public string Display => $"{Code} - {Name}";

}
