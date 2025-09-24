using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class ConfigPrompt
{
    public int Id { get; set; }

    public string TipoPrompt { get; set; } = null!;

    public string Plantilla { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? Version { get; set; }

    public bool? Activo { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public string? UsuarioCreacion { get; set; }
}
