using System;
using System.Collections.Generic;

namespace ShoeStoreLibrary.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Category { get; set; } = null!;

    public string SubCategory { get; set; } = null!;

    public string? Image { get; set; }

    public string Name { get; set; } = null!;

    public string Production { get; set; } = null!;

    public string? Description { get; set; }

    public string Compound { get; set; } = null!;

    public decimal Price { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
