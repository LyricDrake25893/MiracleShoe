using System;
using System.Collections.Generic;

namespace MiracleShoe.Models;

public partial class CustomerOrder
{
    public int OrderId { get; set; }

    public DateOnly OrderDate { get; set; }

    public int ClientUserId { get; set; }

    public virtual AppUser ClientUser { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
