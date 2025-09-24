// src/GradoCerrado.Api/Controllers/StudyController.cs
using GradoCerrado.Application.Interfaces;
using GradoCerrado.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GradoCerrado.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudyController : ControllerBase
{
    private readonly IQuestionGenerationService _questionService;
    private readonly IVectorService _vectorService;
    private readonly ILogger<StudyController> _logger;

    // 🗄️ Almacenamiento temporal en memoria (cambiar por BD más adelante)
    private static readonly List<Student> _students = new();
    private static readonly List<UserStudySession> _sessions = new();

    public StudyController(
        IQuestionGenerationService questionService,
        IVectorService vectorService,
        ILogger<StudyController> logger)
    {
        _questionService = questionService;
        _vectorService = vectorService;
        _logger = logger;
    }

    // 👤 ENDPOINTS DE ESTUDIANTES

    [HttpPost("register")]
    public ActionResult<Student> RegisterStudent([FromBody] RegisterStudentRequest request)
    {
        var existingStudent = _students.FirstOrDefault(s => s.Email == request.Email);
        if (existingStudent != null)
        {
            return BadRequest("El email ya está registrado");
        }

        var student = new Student
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            CurrentLevel = DifficultyLevel.Basic,
            RegistrationDate = DateTime.UtcNow,
            LastAccess = DateTime.UtcNow
        };

        _students.Add(student);
        _logger.LogInformation("Estudiante registrado: {Email}", request.Email);

        return Ok(student);
    }

    [HttpPost("login")]
    public ActionResult<Student> Login([FromBody] LoginRequest request)
    {
        var student = _students.FirstOrDefault(s => s.Email == request.Email);
        if (student == null)
        {
            return NotFound("Estudiante no encontrado");
        }

        student.LastAccess = DateTime.UtcNow;
        _logger.LogInformation("Estudiante logueado: {Email}", request.Email);

        return Ok(student);
    }

    [HttpGet("students/{studentId}/history")]
    public ActionResult<StudentHistoryResponse> GetStudentHistory(Guid studentId)
    {
        var student = _students.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
        {
            return NotFound("Estudiante no encontrado");
        }

        var studentSessions = _sessions.Where(s => s.UserId == studentId).ToList();
        var allAttempts = studentSessions.SelectMany(s => s.QuestionAttempts).ToList();

        var history = new StudentHistoryResponse
        {
            Student = student,
            TotalSessions = studentSessions.Count,
            TotalQuestions = allAttempts.Count,
            TotalCorrect = allAttempts.Count(a => a.IsCorrect),
            OverallSuccessRate = allAttempts.Count > 0 ? (double)allAttempts.Count(a => a.IsCorrect) / allAttempts.Count : 0,
            RecentSessions = studentSessions.OrderByDescending(s => s.StartTime).Take(5).ToList()
        };

        return Ok(history);
    }

    // 📚 ENDPOINTS DE SESIONES DE ESTUDIO

    [HttpPost("start-session")]
    public async Task<ActionResult<StudySessionResponse>> StartStudySession([FromBody] StartStudySessionRequest request)
    {
        try
        {
            _logger.LogInformation("Iniciando sesión de estudio: {Areas}, Dificultad: {Difficulty}",
                string.Join(", ", request.LegalAreas), request.Difficulty);

            // Verificar que el estudiante existe
            if (request.UserId.HasValue)
            {
                var student = _students.FirstOrDefault(s => s.Id == request.UserId);
                if (student == null)
                {
                    return NotFound("Estudiante no encontrado");
                }
            }

            // Generar preguntas para la sesión
            var questions = await _questionService.GenerateRandomQuestions(
                request.LegalAreas,
                request.Difficulty,
                request.QuestionCount);

            if (!questions.Any())
            {
                return BadRequest("No se pudieron generar preguntas para los criterios especificados. Verifica que haya documentos cargados.");
            }

            // Crear sesión de estudio
            var session = new UserStudySession
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId ?? Guid.NewGuid(),
                StartTime = DateTime.UtcNow,
                SelectedLegalAreas = request.LegalAreas,
                Difficulty = request.Difficulty,
                QuestionAttempts = new List<QuestionAttempt>()
            };

            _sessions.Add(session);
            _logger.LogInformation("Sesión creada con {Count} preguntas", questions.Count);

            return Ok(new StudySessionResponse
            {
                Session = session,
                Questions = questions,
                CurrentQuestionIndex = 0,
                TotalQuestions = questions.Count
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error iniciando sesión de estudio");
            return StatusCode(500, $"Error iniciando sesión: {ex.Message}");
        }
    }

    [HttpPost("answer-question")]
    public async Task<ActionResult<QuestionAnswerResponse>> AnswerQuestion([FromBody] AnswerQuestionRequest request)
    {
        try
        {
            var isCorrect = ValidateAnswer(request.QuestionType, request.CorrectAnswer, request.UserAnswer);

            var attempt = new QuestionAttempt
            {
                QuestionId = request.QuestionId,
                UserAnswer = request.UserAnswer,
                IsCorrect = isCorrect,
                AnsweredAt = DateTime.UtcNow,
                TimeSpent = TimeSpan.FromSeconds(request.TimeSpentSeconds),
                ViewedExplanation = false
            };

            // Agregar intento a la sesión si se proporciona sessionId
            if (request.SessionId.HasValue)
            {
                var session = _sessions.FirstOrDefault(s => s.Id == request.SessionId);
                if (session != null)
                {
                    session.QuestionAttempts.Add(attempt);

                    // Actualizar nivel del estudiante si es necesario
                    UpdateStudentLevel(session.UserId);
                }
            }

            _logger.LogInformation("Pregunta respondida: {QuestionId}, Correcta: {IsCorrect}",
                request.QuestionId, isCorrect);

            // Generar pregunta de seguimiento si se especifica
            StudyQuestion? followUpQuestion = null;
            if (request.GenerateFollowUp && !string.IsNullOrEmpty(request.OriginalQuestionText))
            {
                var originalQuestion = CreateQuestionFromRequest(request);
                followUpQuestion = await _questionService.GenerateFollowUpQuestion(originalQuestion, isCorrect);
            }

            return Ok(new QuestionAnswerResponse
            {
                IsCorrect = isCorrect,
                Explanation = request.Explanation,
                Attempt = attempt,
                FollowUpQuestion = followUpQuestion,
                CorrectAnswer = request.CorrectAnswer
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error procesando respuesta de pregunta");
            return StatusCode(500, $"Error procesando respuesta: {ex.Message}");
        }
    }

    [HttpPost("session/{sessionId}/finish")]
    public async Task<ActionResult<StudySessionSummary>> FinishSession(
        Guid sessionId,
        [FromBody] FinishSessionRequest request)
    {
        try
        {
            var session = _sessions.FirstOrDefault(s => s.Id == sessionId);
            if (session != null)
            {
                session.EndTime = DateTime.UtcNow;
            }

            var summary = new StudySessionSummary
            {
                SessionId = sessionId,
                TotalQuestions = request.TotalQuestions,
                CorrectAnswers = request.CorrectAnswers,
                SuccessRate = request.TotalQuestions > 0 ? (double)request.CorrectAnswers / request.TotalQuestions : 0,
                TotalTimeSpent = TimeSpan.FromSeconds(request.TotalTimeSpentSeconds),
                EndTime = DateTime.UtcNow,
                AreaPerformance = request.AreaPerformance ?? new Dictionary<string, double>()
            };

            _logger.LogInformation("Sesión finalizada: {SessionId}, Éxito: {SuccessRate:P}",
                sessionId, summary.SuccessRate);

            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finalizando sesión");
            return StatusCode(500, $"Error finalizando sesión: {ex.Message}");
        }
    }

    // 🔍 ENDPOINTS DE PREGUNTAS

    [HttpGet("random-questions")]
    public async Task<ActionResult<List<StudyQuestion>>> GetRandomQuestions(
        [FromQuery] string areas,
        [FromQuery] string difficulty = "Intermediate",
        [FromQuery] int count = 5)
    {
        try
        {
            var legalAreas = areas.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            if (!legalAreas.Any())
            {
                return BadRequest("Debe especificar al menos un área legal");
            }

            if (!Enum.TryParse<DifficultyLevel>(difficulty, out var difficultyLevel))
            {
                return BadRequest($"Nivel de dificultad inválido: {difficulty}");
            }

            var questions = await _questionService.GenerateRandomQuestions(legalAreas, difficultyLevel, count);

            _logger.LogInformation("Generadas {Count} preguntas aleatorias para áreas: {Areas}",
                questions.Count, string.Join(", ", legalAreas));

            return Ok(questions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generando preguntas aleatorias");
            return StatusCode(500, $"Error generando preguntas: {ex.Message}");
        }
    }

    [HttpGet("search-questions")]
    public async Task<ActionResult<List<StudyQuestion>>> SearchBasedQuestions(
        [FromQuery] string query,
        [FromQuery] string difficulty = "Intermediate",
        [FromQuery] int count = 5)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("La consulta de búsqueda no puede estar vacía");
            }

            if (!Enum.TryParse<DifficultyLevel>(difficulty, out var difficultyLevel))
            {
                return BadRequest($"Nivel de dificultad inválido: {difficulty}");
            }

            var relevantDocs = await _vectorService.SearchSimilarAsync(query, 3);

            if (!relevantDocs.Any())
            {
                return NotFound("No se encontraron documentos relevantes para la consulta");
            }

            var combinedContent = string.Join("\n\n", relevantDocs.Select(r => r.Content));
            var tempDocument = new LegalDocument
            {
                Id = Guid.NewGuid(),
                Title = $"Resultados para: {query}",
                Content = combinedContent,
                LegalAreas = new List<string> { "Búsqueda" },
                Difficulty = difficultyLevel,
                DocumentType = LegalDocumentType.StudyMaterial,
                CreatedAt = DateTime.UtcNow
            };

            var questions = await _questionService.GenerateQuestionsFromDocument(tempDocument, count);

            _logger.LogInformation("Generadas {Count} preguntas basadas en búsqueda: {Query}",
                questions.Count, query);

            return Ok(questions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generando preguntas basadas en búsqueda");
            return StatusCode(500, $"Error generando preguntas: {ex.Message}");
        }
    }

    // 🛠️ MÉTODOS AUXILIARES

    private bool ValidateAnswer(QuestionType questionType, string correctAnswer, string userAnswer)
    {
        return questionType switch
        {
            QuestionType.MultipleChoice => string.Equals(correctAnswer, userAnswer, StringComparison.OrdinalIgnoreCase),
            QuestionType.TrueFalse => string.Equals(correctAnswer, userAnswer, StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private StudyQuestion CreateQuestionFromRequest(AnswerQuestionRequest request)
    {
        return new StudyQuestion
        {
            Id = request.QuestionId,
            QuestionText = request.OriginalQuestionText ?? "",
            Type = request.QuestionType,
            CorrectAnswer = request.CorrectAnswer,
            Explanation = request.Explanation,
            LegalArea = request.LegalArea ?? "",
            Difficulty = request.Difficulty,
            CreatedAt = DateTime.UtcNow
        };
    }

    private void UpdateStudentLevel(Guid studentId)
    {
        var student = _students.FirstOrDefault(s => s.Id == studentId);
        if (student == null) return;

        var studentSessions = _sessions.Where(s => s.UserId == studentId);
        var recentAttempts = studentSessions
            .SelectMany(s => s.QuestionAttempts)
            .OrderByDescending(a => a.AnsweredAt)
            .Take(10)
            .ToList();

        if (recentAttempts.Count >= 5)
        {
            var successRate = (double)recentAttempts.Count(a => a.IsCorrect) / recentAttempts.Count;

            if (successRate >= 0.8 && student.CurrentLevel == DifficultyLevel.Basic)
            {
                student.CurrentLevel = DifficultyLevel.Intermediate;
                _logger.LogInformation("Estudiante {Email} promovido a nivel Intermedio", student.Email);
            }
            else if (successRate >= 0.8 && student.CurrentLevel == DifficultyLevel.Intermediate)
            {
                student.CurrentLevel = DifficultyLevel.Advanced;
                _logger.LogInformation("Estudiante {Email} promovido a nivel Avanzado", student.Email);
            }
            else if (successRate < 0.4 && student.CurrentLevel == DifficultyLevel.Advanced)
            {
                student.CurrentLevel = DifficultyLevel.Intermediate;
                _logger.LogInformation("Estudiante {Email} bajado a nivel Intermedio", student.Email);
            }
            else if (successRate < 0.4 && student.CurrentLevel == DifficultyLevel.Intermediate)
            {
                student.CurrentLevel = DifficultyLevel.Basic;
                _logger.LogInformation("Estudiante {Email} bajado a nivel Básico", student.Email);
            }
        }
    }
}

// 📋 DTOs

public class Student
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DifficultyLevel CurrentLevel { get; set; } = DifficultyLevel.Basic;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public DateTime LastAccess { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}

public class RegisterStudentRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
}

public class StudentHistoryResponse
{
    public Student Student { get; set; } = new();
    public int TotalSessions { get; set; }
    public int TotalQuestions { get; set; }
    public int TotalCorrect { get; set; }
    public double OverallSuccessRate { get; set; }
    public List<UserStudySession> RecentSessions { get; set; } = new();
}

public class StartStudySessionRequest
{
    public Guid? UserId { get; set; }
    public List<string> LegalAreas { get; set; } = new();
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Intermediate;
    public int QuestionCount { get; set; } = 10;
}

public class StudySessionResponse
{
    public UserStudySession Session { get; set; } = new();
    public List<StudyQuestion> Questions { get; set; } = new();
    public int CurrentQuestionIndex { get; set; }
    public int TotalQuestions { get; set; }
}

public class AnswerQuestionRequest
{
    public Guid QuestionId { get; set; }
    public Guid? SessionId { get; set; } // Agregado para vincular con sesión
    public string UserAnswer { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public QuestionType QuestionType { get; set; }
    public int TimeSpentSeconds { get; set; }
    public bool GenerateFollowUp { get; set; } = false;
    public string? OriginalQuestionText { get; set; }
    public string? LegalArea { get; set; }
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Intermediate;
}

public class QuestionAnswerResponse
{
    public bool IsCorrect { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public QuestionAttempt Attempt { get; set; } = new();
    public StudyQuestion? FollowUpQuestion { get; set; }
    public string CorrectAnswer { get; set; } = string.Empty;
}

public class FinishSessionRequest
{
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int TotalTimeSpentSeconds { get; set; }
    public Dictionary<string, double>? AreaPerformance { get; set; }
}

public class StudySessionSummary
{
    public Guid SessionId { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public double SuccessRate { get; set; }
    public TimeSpan TotalTimeSpent { get; set; }
    public DateTime EndTime { get; set; }
    public Dictionary<string, double> AreaPerformance { get; set; } = new();
}