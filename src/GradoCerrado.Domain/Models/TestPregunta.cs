using System;
using System.Collections.Generic;

namespace GradoCerrado.Domain.Models;

public partial class TestPregunta
{
    public int TestId { get; set; }

    public int PreguntaId { get; set; }

    public int Orden { get; set; }

    public string? RespuestaEstudiante { get; set; }

    public bool? Acerto { get; set; }

    public int? Puntaje { get; set; }

    public int? TiempoRespuesta { get; set; }

    public virtual PreguntasGenerada Pregunta { get; set; } = null!;

    public virtual Test Test { get; set; } = null!;
}
