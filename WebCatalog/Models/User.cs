using System;
using System.Collections.Generic;

namespace WebCatalog.Models;

public partial class User
{
    public long Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string? Patronymic { get; set; }

    public virtual ICollection<Models3d> Models3ds { get; set; } = new List<Models3d>();
}
