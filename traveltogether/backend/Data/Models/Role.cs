using System;
using System.Collections.Generic;

namespace Travel_Together.Models;

public partial class Role
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public DateTime? created_at { get; set; }

    public virtual ICollection<User> users { get; set; } = new List<User>();
}
