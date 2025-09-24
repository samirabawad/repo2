using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class QuestionTtsCache
{
    public Guid Id { get; set; }

    public Guid QuestionId { get; set; }

    public string Voice { get; set; } = null!;

    public decimal Rate { get; set; }

    public string AudioUrl { get; set; } = null!;

    public int? DurationMs { get; set; }

    public string TextHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public virtual Question Question { get; set; } = null!;
}
