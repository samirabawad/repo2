using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class AnswerMedium
{
    public Guid Id { get; set; }

    public Guid AttemptId { get; set; }

    public string Tipo { get; set; } = null!;

    public string BlobUrl { get; set; } = null!;

    public int? DuracionMs { get; set; }

    public string? TextoStt { get; set; }

    public decimal? SttConfidence { get; set; }

    public string? SttLang { get; set; }

    public string? SttModel { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Attempt Attempt { get; set; } = null!;
}
