using System;
using System.Collections.Generic;

namespace WPF_Client.Models;

public partial class CurrentProductList
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;
}
