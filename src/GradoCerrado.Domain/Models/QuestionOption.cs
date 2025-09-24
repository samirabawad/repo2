using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class QuestionOption
{
    public Guid Id { get; set; }

    public Guid QuestionId { get; set; }

    public char OptKey { get; set; }

    public string Texto { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public virtual Question Question { get; set; } = null!;
}
