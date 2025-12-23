using System;
using System.Collections.Generic;

namespace DatabaseFirstApproach.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string CustomerAddress { get; set; } = null!;

    public string CustomerPhoneNumber { get; set; } = null!;

    public string CustomerEmail { get; set; } = null!;
}
