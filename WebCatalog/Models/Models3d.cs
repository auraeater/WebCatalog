using System;
using System.Collections.Generic;

namespace WebCatalog.Models;

public partial class Models3d
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string? Description { get; set; }

    public string? Tags { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long UsersId { get; set; }

    public long CategoriesId { get; set; }

    public string? Imageurl { get; set; }

    public virtual Category Categories { get; set; } = null!;

    public virtual User Users { get; set; } = null!;
}
