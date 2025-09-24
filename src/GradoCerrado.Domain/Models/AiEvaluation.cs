using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class AiEvaluation
{
    public Guid Id { get; set; }

    public Guid AttemptId { get; set; }

    public decimal? Score { get; set; }

    public string? Feedback { get; set; }

    public string? Raw { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Attempt Attempt { get; set; } = null!;
}
