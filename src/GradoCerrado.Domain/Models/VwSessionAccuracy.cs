using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class VwSessionAccuracy
{
    public Guid? SessionId { get; set; }

    public Guid? UserId { get; set; }

    public decimal? PctAcierto { get; set; }

    public long? PreguntasResueltas { get; set; }
}
