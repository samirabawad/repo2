using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class QuestionModelAnswer
{
    public Guid QuestionId { get; set; }

    public string TextoModelo { get; set; } = null!;

    public string Refs { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
