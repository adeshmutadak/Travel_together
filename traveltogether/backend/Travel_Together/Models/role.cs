using System;
using System.Collections.Generic;

namespace Travel_Together.Models;

public partial class role
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public DateTime? created_at { get; set; }

    public virtual ICollection<user> users { get; set; } = new List<user>();
}
