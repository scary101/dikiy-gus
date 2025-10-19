using System;
using System.Collections.Generic;

namespace gus_API.Models;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public decimal Total { get; set; }

    public int AddressId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int StatusId { get; set; }

    public virtual ICollection<Accrual> Accruals { get; set; } = new List<Accrual>();

    public virtual Address Address { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
