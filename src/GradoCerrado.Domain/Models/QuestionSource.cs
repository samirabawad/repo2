using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class QuestionSource
{
    public Guid QuestionId { get; set; }

    public string Collection { get; set; } = null!;

    public string PointId { get; set; } = null!;

    public decimal? Relevance { get; set; }

    public string? Payload { get; set; }

    public virtual Question Question { get; set; } = null!;
}
