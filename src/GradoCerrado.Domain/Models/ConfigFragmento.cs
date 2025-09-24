using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class ConfigFragmento
{
    public int Id { get; set; }

    public int NivelDificultad { get; set; }

    public int NumFragmentos { get; set; }

    public int? MaxTokensPorFragmento { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? UsuarioActualizacion { get; set; }

    public virtual NivelesDificultad NivelDificultadNavigation { get; set; } = null!;
}
