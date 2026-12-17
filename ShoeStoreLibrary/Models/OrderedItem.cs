using System;
using System.Collections.Generic;

namespace ShoeStoreLibrary.Models;

public partial class OrderedItem
{
    public int Id { get; set; }

    public int StockItemId { get; set; }

    public int OrderId { get; set; }

    public int Amount { get; set; }

    public decimal Price { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual StockItem StockItem { get; set; } = null!;
}
