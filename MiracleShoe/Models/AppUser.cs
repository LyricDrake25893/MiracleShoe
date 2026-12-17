using System;
using System.Collections.Generic;

namespace MiracleShoe.Models;

public partial class AppUser
{
    public int UserId { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string UserLogin { get; set; } = null!;

    public int RoleId { get; set; }

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();

    public virtual Role Role { get; set; } = null!;
}
