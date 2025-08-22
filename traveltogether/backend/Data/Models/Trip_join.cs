using System;
using System.Collections.Generic;

namespace Travel_Together.Models;

public partial class Trip_join
{
    public int id { get; set; }

    public int trip_id { get; set; }

    public int user_id { get; set; }

    public string? status { get; set; }

    public DateTime? joined_at { get; set; }

    public bool? is_deleted { get; set; }

    public virtual Trip trip { get; set; } = null!;

    public virtual User user { get; set; } = null!;
}
