using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class UserLevel
{
    public Guid UserId { get; set; }

    public int Level { get; set; }

    public int Xp { get; set; }

    public virtual User User { get; set; } = null!;
}
