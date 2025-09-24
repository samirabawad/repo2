using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class UserSetting
{
    public Guid UserId { get; set; }

    public string? Tz { get; set; }

    public string? Idioma { get; set; }

    public string? TtsVoice { get; set; }

    public decimal? TtsRate { get; set; }

    public string Accesibilidad { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
