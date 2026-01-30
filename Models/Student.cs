using System;
using System.Collections.Generic;

namespace WPF_Client.Models;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? Age { get; set; }
}
