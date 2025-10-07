using System;
using System.Collections.Generic;

namespace WebApplication2.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public string? Uid { get; set; }

    public int Price { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Exchange> ExchangeReqests { get; set; } = new List<Exchange>();

    public virtual ICollection<Exchange> ExchangeResponses { get; set; } = new List<Exchange>();

    public virtual AspNetUser? UidNavigation { get; set; }
}
