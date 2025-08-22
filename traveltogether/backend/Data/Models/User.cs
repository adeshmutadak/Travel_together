using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Travel_Together.Models;

public partial class User
{
    [Key]
    public int? id { get; set; }

    public string? full_name { get; set; } = null!;

    public string? email { get; set; } = null!;

    public string? password_hash { get; set; } = null!;

    public string? photo_url { get; set; }

    public int? role_id { get; set; }

    public bool? is_active { get; set; }

    public bool? is_deleted { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual Role role { get; set; } = null!;

    public virtual ICollection<Trip_join> trip_joins { get; set; } = new List<Trip_join>();

    public virtual ICollection<Trip> trips { get; set; } = new List<Trip>();
}
