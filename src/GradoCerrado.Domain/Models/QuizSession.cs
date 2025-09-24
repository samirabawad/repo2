using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class QuizSession
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Modo { get; set; } = null!;

    public int? TotalPregs { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public virtual ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();

    public virtual User User { get; set; } = null!;
}
