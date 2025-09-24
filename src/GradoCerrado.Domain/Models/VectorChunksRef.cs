using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class VectorChunksRef
{
    public Guid Id { get; set; }

    public Guid DocId { get; set; }

    public string Collection { get; set; } = null!;

    public string PointId { get; set; } = null!;

    public int ChunkIdx { get; set; }

    public string? TextSha256 { get; set; }

    public Guid? SubjectId { get; set; }

    public Guid? TopicId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual LegalDoc Doc { get; set; } = null!;

    public virtual Subject? Subject { get; set; }

    public virtual Topic? Topic { get; set; }
}
