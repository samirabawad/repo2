using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

/// <summary>
/// Metadatos de fragmentos jurídicos almacenados en Vector DB
/// </summary>
public partial class FragmentosJuridico
{
    public int Id { get; set; }

    public string Contenido { get; set; } = null!;

    public string Fuente { get; set; } = null!;

    public string? TipoFuente { get; set; }

    public int TemaId { get; set; }

    public DateOnly? FechaDocumento { get; set; }

    public string? EmbeddingId { get; set; }

    public int? TokensCount { get; set; }

    public bool? Activo { get; set; }

    public DateTime? FechaCarga { get; set; }

    public string? UsuarioCarga { get; set; }

    public virtual Tema Tema { get; set; } = null!;
}
