using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

/// <summary>
/// Registro histórico de respuestas de estudiantes para adaptatividad
/// </summary>
public partial class HistorialRespuesta
{
    public int Id { get; set; }

    public int EstudianteId { get; set; }

    public int TemaId { get; set; }

    public int Dificultad { get; set; }

    public bool Acerto { get; set; }

    public string? RespuestaEstudiante { get; set; }

    public int? Puntaje { get; set; }

    public string? Feedback { get; set; }

    public int? TiempoRespuesta { get; set; }

    public DateTime? Fecha { get; set; }

    public virtual NivelesDificultad DificultadNavigation { get; set; } = null!;

    public virtual Estudiante Estudiante { get; set; } = null!;

    public virtual Tema Tema { get; set; } = null!;
}
