using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class Subject
{
    public Guid Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Topic> Topics { get; set; } = new List<Topic>();

    public virtual ICollection<VectorChunksRef> VectorChunksRefs { get; set; } = new List<VectorChunksRef>();
}
