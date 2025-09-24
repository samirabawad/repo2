using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class Attempt
{
    public Guid Id { get; set; }

    public Guid QuizSessionId { get; set; }

    public Guid QuestionId { get; set; }

    public string? RespuestaOpciones { get; set; }

    public bool? RespuestaVf { get; set; }

    public string? RespuestaTexto { get; set; }

    public bool? EsCorrecta { get; set; }

    public int? TiempoMs { get; set; }

    public string Source { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AiEvaluation> AiEvaluations { get; set; } = new List<AiEvaluation>();

    public virtual ICollection<AnswerMedium> AnswerMedia { get; set; } = new List<AnswerMedium>();

    public virtual Question Question { get; set; } = null!;

    public virtual QuizSession QuizSession { get; set; } = null!;
}
