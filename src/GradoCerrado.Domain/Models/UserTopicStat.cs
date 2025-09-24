using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class UserTopicStat
{
    public Guid UserId { get; set; }

    public Guid TopicId { get; set; }

    public int Preguntas { get; set; }

    public int Aciertos { get; set; }

    public DateTime LastUpdate { get; set; }

    public virtual Topic Topic { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
