using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

/// <summary>
/// Tabla de estudiantes registrados en el sistema tutor
/// </summary>
public partial class Estudiante
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int? NivelActual { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? UltimoAcceso { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<HistorialRespuesta> HistorialRespuesta { get; set; } = new List<HistorialRespuesta>();

    public virtual NivelesDificultad? NivelActualNavigation { get; set; }

    public virtual ICollection<PreguntasGenerada> PreguntasGenerada { get; set; } = new List<PreguntasGenerada>();

    public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
}
