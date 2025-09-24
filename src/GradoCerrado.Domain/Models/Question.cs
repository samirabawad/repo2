using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class Question
{
    public Guid Id { get; set; }

    public Guid? TopicId { get; set; }

    public string Enunciado { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public short Dificultad { get; set; }

    public bool? VfCorrect { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AiGeneration> AiGenerations { get; set; } = new List<AiGeneration>();

    public virtual ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();

    public virtual QuestionModelAnswer? QuestionModelAnswer { get; set; }

    public virtual ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();

    public virtual ICollection<QuestionSource> QuestionSources { get; set; } = new List<QuestionSource>();

    public virtual ICollection<QuestionTtsCache> QuestionTtsCaches { get; set; } = new List<QuestionTtsCache>();

    public virtual Topic? Topic { get; set; }
}
