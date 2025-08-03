using System;
using System.Collections.Generic;

namespace Travel_Together.Models;

public partial class user
{
    public int id { get; set; }

    public string full_name { get; set; } = null!;

    public string email { get; set; } = null!;

    public string password_hash { get; set; } = null!;

    public string? photo_url { get; set; }

    public int role_id { get; set; }

    public bool? is_active { get; set; }

    public bool? is_deleted { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual role role { get; set; } = null!;

    public virtual ICollection<trip_join> trip_joins { get; set; } = new List<trip_join>();

    public virtual ICollection<trip> trips { get; set; } = new List<trip>();
}
