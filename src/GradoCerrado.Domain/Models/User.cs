using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;

    public string? Nombre { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<QuizSession> QuizSessions { get; set; } = new List<QuizSession>();

    public virtual ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();

    public virtual UserLevel? UserLevel { get; set; }

    public virtual UserSetting? UserSetting { get; set; }

    public virtual ICollection<UserTopicStat> UserTopicStats { get; set; } = new List<UserTopicStat>();
}
