using System;
using System.Collections.Generic;

namespace Travel_Together.Models;

public partial class trip
{
    public int id { get; set; }

    public string title { get; set; } = null!;

    public string? description { get; set; }

    public string? destination { get; set; }

    public DateOnly start_date { get; set; }

    public DateOnly end_date { get; set; }

    public decimal total_expense { get; set; }

    public int max_members { get; set; }

    public int? current_members { get; set; }

    public string? status { get; set; }

    public int created_by { get; set; }

    public bool? is_deleted { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual user created_byNavigation { get; set; } = null!;

    public virtual ICollection<trip_image> trip_images { get; set; } = new List<trip_image>();

    public virtual ICollection<trip_join> trip_joins { get; set; } = new List<trip_join>();
}
