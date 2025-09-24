using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class Test
{
    public int Id { get; set; }

    public int EstudianteId { get; set; }

    public string? TipoTest { get; set; }

    public int? PuntajeTotal { get; set; }

    public bool? Completado { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public int? DuracionTotal { get; set; }

    public virtual Estudiante Estudiante { get; set; } = null!;

    public virtual ICollection<TestPregunta> TestPregunta { get; set; } = new List<TestPregunta>();
}
