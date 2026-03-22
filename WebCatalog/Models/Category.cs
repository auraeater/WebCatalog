using System;
using System.Collections.Generic;

namespace WebCatalog.Models;

public partial class Category
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Slug { get; set; }

    public virtual ICollection<Models3d> Models3ds { get; set; } = new List<Models3d>();
}
