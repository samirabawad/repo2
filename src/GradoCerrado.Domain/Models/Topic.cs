using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class Topic
{
    public Guid Id { get; set; }

    public Guid SubjectId { get; set; }

    public string Nombre { get; set; } = null!;

    public Guid? ParentTopicId { get; set; }

    public virtual ICollection<Topic> InverseParentTopic { get; set; } = new List<Topic>();

    public virtual Topic? ParentTopic { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual Subject Subject { get; set; } = null!;

    public virtual ICollection<UserTopicStat> UserTopicStats { get; set; } = new List<UserTopicStat>();

    public virtual ICollection<VectorChunksRef> VectorChunksRefs { get; set; } = new List<VectorChunksRef>();
}
