using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class Area
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public double? Importancia { get; set; }

    public bool? Activo { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<Tema> Temas { get; set; } = new List<Tema>();
}
