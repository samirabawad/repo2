using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class Tema
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int AreaId { get; set; }

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual ICollection<FragmentosJuridico> FragmentosJuridicos { get; set; } = new List<FragmentosJuridico>();

    public virtual ICollection<HistorialRespuesta> HistorialRespuesta { get; set; } = new List<HistorialRespuesta>();

    public virtual ICollection<PreguntasGenerada> PreguntasGenerada { get; set; } = new List<PreguntasGenerada>();
}
