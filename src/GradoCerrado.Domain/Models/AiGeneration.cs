using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class AiGeneration
{
    public Guid Id { get; set; }

    public Guid? QuestionId { get; set; }

    public string Prompt { get; set; } = null!;

    public string? Provider { get; set; }

    public string? Model { get; set; }

    public decimal? Temperature { get; set; }

    public decimal? TopP { get; set; }

    public string? RawResponse { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Question? Question { get; set; }
}
