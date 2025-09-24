using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class PreguntasGenerada
{
    public int Id { get; set; }

    public int EstudianteId { get; set; }

    public int TemaId { get; set; }

    public string PreguntaTexto { get; set; } = null!;

    public string RespuestaModelo { get; set; } = null!;

    public int NivelDificultad { get; set; }

    public string? FragmentosUsados { get; set; }

    public string? PromptUsado { get; set; }

    public string? RespuestaLlm { get; set; }

    public bool? Utilizada { get; set; }

    public DateTime? FechaGeneracion { get; set; }

    public virtual Estudiante Estudiante { get; set; } = null!;

    public virtual NivelesDificultad NivelDificultadNavigation { get; set; } = null!;

    public virtual Tema Tema { get; set; } = null!;

    public virtual ICollection<TestPregunta> TestPregunta { get; set; } = new List<TestPregunta>();
}
