using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class UserBadge
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string BadgeCode { get; set; } = null!;

    public DateTime GrantedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
