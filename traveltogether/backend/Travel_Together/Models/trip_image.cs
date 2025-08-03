using System;
using System.Collections.Generic;

namespace Travel_Together.Models;

public partial class trip_image
{
    public int id { get; set; }

    public int trip_id { get; set; }

    public string image_url { get; set; } = null!;

    public DateTime? uploaded_at { get; set; }

    public bool? is_deleted { get; set; }

    public virtual trip trip { get; set; } = null!;
}
