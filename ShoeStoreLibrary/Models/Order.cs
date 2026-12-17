using System;
using System.Collections.Generic;

namespace ShoeStoreLibrary.Models;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateOnly Date { get; set; }

    public virtual ICollection<OrderedItem> OrderedItems { get; set; } = new List<OrderedItem>();

    public virtual User User { get; set; } = null!;
}
