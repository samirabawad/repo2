using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class ConfiguracionDificultad
{
    public int Id { get; set; }

    public double? PesoAciertos { get; set; }

    public double? PesoDificultad { get; set; }

    public int? VentanaHistorial { get; set; }

    public int? NivelDefault { get; set; }

    public bool? Activo { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? UsuarioActualizacion { get; set; }

    public virtual NivelesDificultad? NivelDefaultNavigation { get; set; }
}
