using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class LegalDoc
{
    public Guid Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Tipo { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? StorageUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<VectorChunksRef> VectorChunksRefs { get; set; } = new List<VectorChunksRef>();
}
