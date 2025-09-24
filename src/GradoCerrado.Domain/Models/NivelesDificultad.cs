using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class NivelesDificultad
{
    public int Nivel { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ConfigFragmento? ConfigFragmento { get; set; }

    public virtual ICollection<ConfiguracionDificultad> ConfiguracionDificultads { get; set; } = new List<ConfiguracionDificultad>();

    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    public virtual ICollection<HistorialRespuesta> HistorialRespuesta { get; set; } = new List<HistorialRespuesta>();

    public virtual ICollection<PreguntasGenerada> PreguntasGenerada { get; set; } = new List<PreguntasGenerada>();
}
