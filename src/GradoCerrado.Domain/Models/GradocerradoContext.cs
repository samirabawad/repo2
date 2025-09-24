using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GradoCerrado.Domain.Models;

public partial class GradocerradoContext : DbContext
{
    public GradocerradoContext()
    {
    }

    public GradocerradoContext(DbContextOptions<GradocerradoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AiEvaluation> AiEvaluations { get; set; }

    public virtual DbSet<AiGeneration> AiGenerations { get; set; }

    public virtual DbSet<AnswerMedium> AnswerMedia { get; set; }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<Attempt> Attempts { get; set; }

    public virtual DbSet<ConfigFragmento> ConfigFragmentos { get; set; }

    public virtual DbSet<ConfigPrompt> ConfigPrompts { get; set; }

    public virtual DbSet<ConfiguracionDificultad> ConfiguracionDificultads { get; set; }

    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    public virtual DbSet<FragmentosJuridico> FragmentosJuridicos { get; set; }

    public virtual DbSet<HistorialRespuesta> HistorialRespuestas { get; set; }

    public virtual DbSet<LegalDoc> LegalDocs { get; set; }

    public virtual DbSet<NivelesDificultad> NivelesDificultads { get; set; }

    public virtual DbSet<PreguntasGenerada> PreguntasGeneradas { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionModelAnswer> QuestionModelAnswers { get; set; }

    public virtual DbSet<QuestionOption> QuestionOptions { get; set; }

    public virtual DbSet<QuestionSource> QuestionSources { get; set; }

    public virtual DbSet<QuestionTtsCache> QuestionTtsCaches { get; set; }

    public virtual DbSet<QuizSession> QuizSessions { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Tema> Temas { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<TestPregunta> TestPreguntas { get; set; }

    public virtual DbSet<Topic> Topics { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserBadge> UserBadges { get; set; }

    public virtual DbSet<UserLevel> UserLevels { get; set; }

    public virtual DbSet<UserSetting> UserSettings { get; set; }

    public virtual DbSet<UserTopicStat> UserTopicStats { get; set; }

    public virtual DbSet<VectorChunksRef> VectorChunksRefs { get; set; }

    public virtual DbSet<VwSessionAccuracy> VwSessionAccuracies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=pg-gradocerrado.postgres.database.azure.com;Database=gradocerrado;Username=adminuser;Password=Derecho2024.;Port=5432;Trust Server Certificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiEvaluation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ai_evaluations_pkey");

            entity.ToTable("ai_evaluations");

            entity.HasIndex(e => e.AttemptId, "idx_ai_eval_attempt");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.AttemptId).HasColumnName("attempt_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Feedback).HasColumnName("feedback");
            entity.Property(e => e.Raw)
                .HasColumnType("jsonb")
                .HasColumnName("raw");
            entity.Property(e => e.Score).HasColumnName("score");

            entity.HasOne(d => d.Attempt).WithMany(p => p.AiEvaluations)
                .HasForeignKey(d => d.AttemptId)
                .HasConstraintName("ai_evaluations_attempt_id_fkey");
        });

        modelBuilder.Entity<AiGeneration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ai_generations_pkey");

            entity.ToTable("ai_generations");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Model).HasColumnName("model");
            entity.Property(e => e.Prompt).HasColumnName("prompt");
            entity.Property(e => e.Provider).HasColumnName("provider");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.RawResponse)
                .HasColumnType("jsonb")
                .HasColumnName("raw_response");
            entity.Property(e => e.Temperature).HasColumnName("temperature");
            entity.Property(e => e.TopP).HasColumnName("top_p");

            entity.HasOne(d => d.Question).WithMany(p => p.AiGenerations)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("ai_generations_question_id_fkey");
        });

        modelBuilder.Entity<AnswerMedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("answer_media_pkey");

            entity.ToTable("answer_media");

            entity.HasIndex(e => e.AttemptId, "idx_answer_media_attempt");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.AttemptId).HasColumnName("attempt_id");
            entity.Property(e => e.BlobUrl).HasColumnName("blob_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DuracionMs).HasColumnName("duracion_ms");
            entity.Property(e => e.SttConfidence).HasColumnName("stt_confidence");
            entity.Property(e => e.SttLang).HasColumnName("stt_lang");
            entity.Property(e => e.SttModel).HasColumnName("stt_model");
            entity.Property(e => e.TextoStt).HasColumnName("texto_stt");
            entity.Property(e => e.Tipo).HasColumnName("tipo");

            entity.HasOne(d => d.Attempt).WithMany(p => p.AnswerMedia)
                .HasForeignKey(d => d.AttemptId)
                .HasConstraintName("answer_media_attempt_id_fkey");
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("areas_pkey");

            entity.ToTable("areas", "preguntas");

            entity.HasIndex(e => e.Nombre, "areas_nombre_key").IsUnique();

            entity.HasIndex(e => e.Activo, "idx_areas_activo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Importancia)
                .HasDefaultValueSql("0.5")
                .HasColumnName("importancia");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Attempt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("attempts_pkey");

            entity.ToTable("attempts");

            entity.HasIndex(e => e.CreatedAt, "idx_attempts_created");

            entity.HasIndex(e => e.QuestionId, "idx_attempts_question");

            entity.HasIndex(e => e.QuizSessionId, "idx_attempts_session");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EsCorrecta).HasColumnName("es_correcta");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.QuizSessionId).HasColumnName("quiz_session_id");
            entity.Property(e => e.RespuestaOpciones)
                .HasColumnType("jsonb")
                .HasColumnName("respuesta_opciones");
            entity.Property(e => e.RespuestaTexto).HasColumnName("respuesta_texto");
            entity.Property(e => e.RespuestaVf).HasColumnName("respuesta_vf");
            entity.Property(e => e.Source)
                .HasDefaultValueSql("'text'::text")
                .HasColumnName("source");
            entity.Property(e => e.TiempoMs).HasColumnName("tiempo_ms");

            entity.HasOne(d => d.Question).WithMany(p => p.Attempts)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("attempts_question_id_fkey");

            entity.HasOne(d => d.QuizSession).WithMany(p => p.Attempts)
                .HasForeignKey(d => d.QuizSessionId)
                .HasConstraintName("attempts_quiz_session_id_fkey");
        });

        modelBuilder.Entity<ConfigFragmento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("config_fragmentos_pkey");

            entity.ToTable("config_fragmentos", "preguntas");

            entity.HasIndex(e => e.NivelDificultad, "config_fragmentos_nivel_dificultad_key").IsUnique();

            entity.HasIndex(e => e.NivelDificultad, "idx_config_fragmentos_nivel");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_actualizacion");
            entity.Property(e => e.MaxTokensPorFragmento)
                .HasDefaultValue(300)
                .HasColumnName("max_tokens_por_fragmento");
            entity.Property(e => e.NivelDificultad).HasColumnName("nivel_dificultad");
            entity.Property(e => e.NumFragmentos).HasColumnName("num_fragmentos");
            entity.Property(e => e.UsuarioActualizacion)
                .HasMaxLength(100)
                .HasColumnName("usuario_actualizacion");

            entity.HasOne(d => d.NivelDificultadNavigation).WithOne(p => p.ConfigFragmento)
                .HasForeignKey<ConfigFragmento>(d => d.NivelDificultad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("config_fragmentos_nivel_dificultad_fkey");
        });

        modelBuilder.Entity<ConfigPrompt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("config_prompts_pkey");

            entity.ToTable("config_prompts", "preguntas");

            entity.HasIndex(e => new { e.TipoPrompt, e.Activo }, "idx_config_prompts_tipo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Plantilla).HasColumnName("plantilla");
            entity.Property(e => e.TipoPrompt)
                .HasMaxLength(50)
                .HasColumnName("tipo_prompt");
            entity.Property(e => e.UsuarioCreacion)
                .HasMaxLength(100)
                .HasColumnName("usuario_creacion");
            entity.Property(e => e.Version)
                .HasDefaultValue(1)
                .HasColumnName("version");
        });

        modelBuilder.Entity<ConfiguracionDificultad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("configuracion_dificultad_pkey");

            entity.ToTable("configuracion_dificultad", "preguntas");

            entity.HasIndex(e => e.Activo, "idx_config_dificultad_activo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_actualizacion");
            entity.Property(e => e.NivelDefault)
                .HasDefaultValue(1)
                .HasColumnName("nivel_default");
            entity.Property(e => e.PesoAciertos)
                .HasDefaultValueSql("0.6")
                .HasColumnName("peso_aciertos");
            entity.Property(e => e.PesoDificultad)
                .HasDefaultValueSql("0.4")
                .HasColumnName("peso_dificultad");
            entity.Property(e => e.UsuarioActualizacion)
                .HasMaxLength(100)
                .HasColumnName("usuario_actualizacion");
            entity.Property(e => e.VentanaHistorial)
                .HasDefaultValue(10)
                .HasColumnName("ventana_historial");

            entity.HasOne(d => d.NivelDefaultNavigation).WithMany(p => p.ConfiguracionDificultads)
                .HasForeignKey(d => d.NivelDefault)
                .HasConstraintName("configuracion_dificultad_nivel_default_fkey");
        });

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("estudiantes_pkey");

            entity.ToTable("estudiantes", "preguntas", tb => tb.HasComment("Tabla de estudiantes registrados en el sistema tutor"));

            entity.HasIndex(e => e.Email, "estudiantes_email_key").IsUnique();

            entity.HasIndex(e => e.Activo, "idx_estudiantes_activo");

            entity.HasIndex(e => e.Email, "idx_estudiantes_email");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.NivelActual)
                .HasDefaultValue(1)
                .HasColumnName("nivel_actual");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.UltimoAcceso)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ultimo_acceso");

            entity.HasOne(d => d.NivelActualNavigation).WithMany(p => p.Estudiantes)
                .HasForeignKey(d => d.NivelActual)
                .HasConstraintName("estudiantes_nivel_actual_fkey");
        });

        modelBuilder.Entity<FragmentosJuridico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("fragmentos_juridicos_pkey");

            entity.ToTable("fragmentos_juridicos", "preguntas", tb => tb.HasComment("Metadatos de fragmentos jurídicos almacenados en Vector DB"));

            entity.HasIndex(e => e.Activo, "idx_fragmentos_activo");

            entity.HasIndex(e => e.Fuente, "idx_fragmentos_fuente");

            entity.HasIndex(e => e.TemaId, "idx_fragmentos_tema");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Contenido).HasColumnName("contenido");
            entity.Property(e => e.EmbeddingId)
                .HasMaxLength(500)
                .HasColumnName("embedding_id");
            entity.Property(e => e.FechaCarga)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_carga");
            entity.Property(e => e.FechaDocumento).HasColumnName("fecha_documento");
            entity.Property(e => e.Fuente)
                .HasMaxLength(200)
                .HasColumnName("fuente");
            entity.Property(e => e.TemaId).HasColumnName("tema_id");
            entity.Property(e => e.TipoFuente)
                .HasMaxLength(50)
                .HasColumnName("tipo_fuente");
            entity.Property(e => e.TokensCount)
                .HasDefaultValue(0)
                .HasColumnName("tokens_count");
            entity.Property(e => e.UsuarioCarga)
                .HasMaxLength(100)
                .HasDefaultValueSql("'system'::character varying")
                .HasColumnName("usuario_carga");

            entity.HasOne(d => d.Tema).WithMany(p => p.FragmentosJuridicos)
                .HasForeignKey(d => d.TemaId)
                .HasConstraintName("fragmentos_juridicos_tema_id_fkey");
        });

        modelBuilder.Entity<HistorialRespuesta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("historial_respuestas_pkey");

            entity.ToTable("historial_respuestas", "preguntas", tb => tb.HasComment("Registro histórico de respuestas de estudiantes para adaptatividad"));

            entity.HasIndex(e => e.Dificultad, "idx_historial_dificultad");

            entity.HasIndex(e => e.EstudianteId, "idx_historial_estudiante");

            entity.HasIndex(e => e.Fecha, "idx_historial_fecha").IsDescending();

            entity.HasIndex(e => e.TemaId, "idx_historial_tema");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Acerto).HasColumnName("acerto");
            entity.Property(e => e.Dificultad).HasColumnName("dificultad");
            entity.Property(e => e.EstudianteId).HasColumnName("estudiante_id");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha");
            entity.Property(e => e.Feedback).HasColumnName("feedback");
            entity.Property(e => e.Puntaje).HasColumnName("puntaje");
            entity.Property(e => e.RespuestaEstudiante).HasColumnName("respuesta_estudiante");
            entity.Property(e => e.TemaId).HasColumnName("tema_id");
            entity.Property(e => e.TiempoRespuesta).HasColumnName("tiempo_respuesta");

            entity.HasOne(d => d.DificultadNavigation).WithMany(p => p.HistorialRespuesta)
                .HasForeignKey(d => d.Dificultad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("historial_respuestas_dificultad_fkey");

            entity.HasOne(d => d.Estudiante).WithMany(p => p.HistorialRespuesta)
                .HasForeignKey(d => d.EstudianteId)
                .HasConstraintName("historial_respuestas_estudiante_id_fkey");

            entity.HasOne(d => d.Tema).WithMany(p => p.HistorialRespuesta)
                .HasForeignKey(d => d.TemaId)
                .HasConstraintName("historial_respuestas_tema_id_fkey");
        });

        modelBuilder.Entity<LegalDoc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("legal_docs_pkey");

            entity.ToTable("legal_docs");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.StorageUrl).HasColumnName("storage_url");
            entity.Property(e => e.Tipo).HasColumnName("tipo");
            entity.Property(e => e.Titulo).HasColumnName("titulo");
        });

        modelBuilder.Entity<NivelesDificultad>(entity =>
        {
            entity.HasKey(e => e.Nivel).HasName("niveles_dificultad_pkey");

            entity.ToTable("niveles_dificultad", "preguntas");

            entity.Property(e => e.Nivel)
                .ValueGeneratedNever()
                .HasColumnName("nivel");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<PreguntasGenerada>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("preguntas_generadas_pkey");

            entity.ToTable("preguntas_generadas", "preguntas");

            entity.HasIndex(e => e.EstudianteId, "idx_preguntas_estudiante");

            entity.HasIndex(e => e.NivelDificultad, "idx_preguntas_nivel");

            entity.HasIndex(e => e.TemaId, "idx_preguntas_tema");

            entity.HasIndex(e => e.Utilizada, "idx_preguntas_utilizada");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EstudianteId).HasColumnName("estudiante_id");
            entity.Property(e => e.FechaGeneracion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_generacion");
            entity.Property(e => e.FragmentosUsados)
                .HasColumnType("jsonb")
                .HasColumnName("fragmentos_usados");
            entity.Property(e => e.NivelDificultad).HasColumnName("nivel_dificultad");
            entity.Property(e => e.PreguntaTexto).HasColumnName("pregunta_texto");
            entity.Property(e => e.PromptUsado).HasColumnName("prompt_usado");
            entity.Property(e => e.RespuestaLlm)
                .HasColumnType("jsonb")
                .HasColumnName("respuesta_llm");
            entity.Property(e => e.RespuestaModelo).HasColumnName("respuesta_modelo");
            entity.Property(e => e.TemaId).HasColumnName("tema_id");
            entity.Property(e => e.Utilizada)
                .HasDefaultValue(false)
                .HasColumnName("utilizada");

            entity.HasOne(d => d.Estudiante).WithMany(p => p.PreguntasGenerada)
                .HasForeignKey(d => d.EstudianteId)
                .HasConstraintName("preguntas_generadas_estudiante_id_fkey");

            entity.HasOne(d => d.NivelDificultadNavigation).WithMany(p => p.PreguntasGenerada)
                .HasForeignKey(d => d.NivelDificultad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preguntas_generadas_nivel_dificultad_fkey");

            entity.HasOne(d => d.Tema).WithMany(p => p.PreguntasGenerada)
                .HasForeignKey(d => d.TemaId)
                .HasConstraintName("preguntas_generadas_tema_id_fkey");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("questions_pkey");

            entity.ToTable("questions");

            entity.HasIndex(e => new { e.TopicId, e.Dificultad, e.Tipo }, "idx_questions_topic").HasFilter("is_active");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Dificultad)
                .HasDefaultValue((short)3)
                .HasColumnName("dificultad");
            entity.Property(e => e.Enunciado).HasColumnName("enunciado");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Tipo).HasColumnName("tipo");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.VfCorrect).HasColumnName("vf_correct");

            entity.HasOne(d => d.Topic).WithMany(p => p.Questions)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("questions_topic_id_fkey");
        });

        modelBuilder.Entity<QuestionModelAnswer>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("question_model_answer_pkey");

            entity.ToTable("question_model_answer");

            entity.Property(e => e.QuestionId)
                .ValueGeneratedNever()
                .HasColumnName("question_id");
            entity.Property(e => e.Refs)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("refs");
            entity.Property(e => e.TextoModelo).HasColumnName("texto_modelo");

            entity.HasOne(d => d.Question).WithOne(p => p.QuestionModelAnswer)
                .HasForeignKey<QuestionModelAnswer>(d => d.QuestionId)
                .HasConstraintName("question_model_answer_question_id_fkey");
        });

        modelBuilder.Entity<QuestionOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("question_options_pkey");

            entity.ToTable("question_options");

            entity.HasIndex(e => e.QuestionId, "idx_qopts_question");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.IsCorrect)
                .HasDefaultValue(false)
                .HasColumnName("is_correct");
            entity.Property(e => e.OptKey)
                .HasMaxLength(1)
                .HasColumnName("opt_key");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.Texto).HasColumnName("texto");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionOptions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("question_options_question_id_fkey");
        });

        modelBuilder.Entity<QuestionSource>(entity =>
        {
            entity.HasKey(e => new { e.QuestionId, e.Collection, e.PointId }).HasName("question_sources_pkey");

            entity.ToTable("question_sources");

            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.Collection).HasColumnName("collection");
            entity.Property(e => e.PointId).HasColumnName("point_id");
            entity.Property(e => e.Payload)
                .HasColumnType("jsonb")
                .HasColumnName("payload");
            entity.Property(e => e.Relevance).HasColumnName("relevance");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionSources)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("question_sources_question_id_fkey");
        });

        modelBuilder.Entity<QuestionTtsCache>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("question_tts_cache_pkey");

            entity.ToTable("question_tts_cache");

            entity.HasIndex(e => e.QuestionId, "idx_tts_cache_q");

            entity.HasIndex(e => new { e.QuestionId, e.Voice, e.Rate, e.TextHash }, "question_tts_cache_question_id_voice_rate_text_hash_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.AudioUrl).HasColumnName("audio_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DurationMs).HasColumnName("duration_ms");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.Rate)
                .HasDefaultValueSql("1.0")
                .HasColumnName("rate");
            entity.Property(e => e.TextHash).HasColumnName("text_hash");
            entity.Property(e => e.Voice).HasColumnName("voice");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionTtsCaches)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("question_tts_cache_question_id_fkey");
        });

        modelBuilder.Entity<QuizSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("quiz_sessions_pkey");

            entity.ToTable("quiz_sessions");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.FinishedAt).HasColumnName("finished_at");
            entity.Property(e => e.Modo).HasColumnName("modo");
            entity.Property(e => e.StartedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("started_at");
            entity.Property(e => e.TotalPregs).HasColumnName("total_pregs");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.QuizSessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("quiz_sessions_user_id_fkey");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("subjects_pkey");

            entity.ToTable("subjects");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.Nombre).HasColumnName("nombre");
        });

        modelBuilder.Entity<Tema>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("temas_pkey");

            entity.ToTable("temas", "preguntas");

            entity.HasIndex(e => e.Activo, "idx_temas_activo");

            entity.HasIndex(e => e.AreaId, "idx_temas_area");

            entity.HasIndex(e => new { e.Nombre, e.AreaId }, "unique_tema_area").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.AreaId).HasColumnName("area_id");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");

            entity.HasOne(d => d.Area).WithMany(p => p.Temas)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("temas_area_id_fkey");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tests_pkey");

            entity.ToTable("tests", "preguntas");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Completado)
                .HasDefaultValue(false)
                .HasColumnName("completado");
            entity.Property(e => e.DuracionTotal).HasColumnName("duracion_total");
            entity.Property(e => e.EstudianteId).HasColumnName("estudiante_id");
            entity.Property(e => e.FechaFin)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.PuntajeTotal).HasColumnName("puntaje_total");
            entity.Property(e => e.TipoTest)
                .HasMaxLength(50)
                .HasColumnName("tipo_test");

            entity.HasOne(d => d.Estudiante).WithMany(p => p.Tests)
                .HasForeignKey(d => d.EstudianteId)
                .HasConstraintName("tests_estudiante_id_fkey");
        });

        modelBuilder.Entity<TestPregunta>(entity =>
        {
            entity.HasKey(e => new { e.TestId, e.PreguntaId }).HasName("test_preguntas_pkey");

            entity.ToTable("test_preguntas", "preguntas");

            entity.Property(e => e.TestId).HasColumnName("test_id");
            entity.Property(e => e.PreguntaId).HasColumnName("pregunta_id");
            entity.Property(e => e.Acerto).HasColumnName("acerto");
            entity.Property(e => e.Orden).HasColumnName("orden");
            entity.Property(e => e.Puntaje).HasColumnName("puntaje");
            entity.Property(e => e.RespuestaEstudiante).HasColumnName("respuesta_estudiante");
            entity.Property(e => e.TiempoRespuesta).HasColumnName("tiempo_respuesta");

            entity.HasOne(d => d.Pregunta).WithMany(p => p.TestPregunta)
                .HasForeignKey(d => d.PreguntaId)
                .HasConstraintName("test_preguntas_pregunta_id_fkey");

            entity.HasOne(d => d.Test).WithMany(p => p.TestPregunta)
                .HasForeignKey(d => d.TestId)
                .HasConstraintName("test_preguntas_test_id_fkey");
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("topics_pkey");

            entity.ToTable("topics");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.Nombre).HasColumnName("nombre");
            entity.Property(e => e.ParentTopicId).HasColumnName("parent_topic_id");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");

            entity.HasOne(d => d.ParentTopic).WithMany(p => p.InverseParentTopic)
                .HasForeignKey(d => d.ParentTopicId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("topics_parent_topic_id_fkey");

            entity.HasOne(d => d.Subject).WithMany(p => p.Topics)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("topics_subject_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Nombre).HasColumnName("nombre");
        });

        modelBuilder.Entity<UserBadge>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_badges_pkey");

            entity.ToTable("user_badges");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.BadgeCode).HasColumnName("badge_code");
            entity.Property(e => e.GrantedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("granted_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserBadges)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_badges_user_id_fkey");
        });

        modelBuilder.Entity<UserLevel>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("user_levels_pkey");

            entity.ToTable("user_levels");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.Level)
                .HasDefaultValue(1)
                .HasColumnName("level");
            entity.Property(e => e.Xp)
                .HasDefaultValue(0)
                .HasColumnName("xp");

            entity.HasOne(d => d.User).WithOne(p => p.UserLevel)
                .HasForeignKey<UserLevel>(d => d.UserId)
                .HasConstraintName("user_levels_user_id_fkey");
        });

        modelBuilder.Entity<UserSetting>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("user_settings_pkey");

            entity.ToTable("user_settings");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.Accesibilidad)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("accesibilidad");
            entity.Property(e => e.Idioma)
                .HasDefaultValueSql("'es-CL'::text")
                .HasColumnName("idioma");
            entity.Property(e => e.TtsRate)
                .HasDefaultValueSql("1.0")
                .HasColumnName("tts_rate");
            entity.Property(e => e.TtsVoice)
                .HasDefaultValueSql("'es-CL-JavieraNeural'::text")
                .HasColumnName("tts_voice");
            entity.Property(e => e.Tz)
                .HasDefaultValueSql("'America/Santiago'::text")
                .HasColumnName("tz");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.User).WithOne(p => p.UserSetting)
                .HasForeignKey<UserSetting>(d => d.UserId)
                .HasConstraintName("user_settings_user_id_fkey");
        });

        modelBuilder.Entity<UserTopicStat>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.TopicId }).HasName("user_topic_stats_pkey");

            entity.ToTable("user_topic_stats");

            entity.HasIndex(e => new { e.UserId, e.TopicId }, "idx_user_topic_stats");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.Aciertos)
                .HasDefaultValue(0)
                .HasColumnName("aciertos");
            entity.Property(e => e.LastUpdate)
                .HasDefaultValueSql("now()")
                .HasColumnName("last_update");
            entity.Property(e => e.Preguntas)
                .HasDefaultValue(0)
                .HasColumnName("preguntas");

            entity.HasOne(d => d.Topic).WithMany(p => p.UserTopicStats)
                .HasForeignKey(d => d.TopicId)
                .HasConstraintName("user_topic_stats_topic_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserTopicStats)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_topic_stats_user_id_fkey");
        });

        modelBuilder.Entity<VectorChunksRef>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vector_chunks_ref_pkey");

            entity.ToTable("vector_chunks_ref");

            entity.HasIndex(e => new { e.DocId, e.ChunkIdx }, "idx_vector_chunks_doc");

            entity.HasIndex(e => e.TopicId, "idx_vector_chunks_topic");

            entity.HasIndex(e => new { e.Collection, e.PointId }, "vector_chunks_ref_collection_point_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("uuid_via_md5()")
                .HasColumnName("id");
            entity.Property(e => e.ChunkIdx).HasColumnName("chunk_idx");
            entity.Property(e => e.Collection).HasColumnName("collection");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocId).HasColumnName("doc_id");
            entity.Property(e => e.PointId).HasColumnName("point_id");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");
            entity.Property(e => e.TextSha256).HasColumnName("text_sha256");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");

            entity.HasOne(d => d.Doc).WithMany(p => p.VectorChunksRefs)
                .HasForeignKey(d => d.DocId)
                .HasConstraintName("vector_chunks_ref_doc_id_fkey");

            entity.HasOne(d => d.Subject).WithMany(p => p.VectorChunksRefs)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("vector_chunks_ref_subject_id_fkey");

            entity.HasOne(d => d.Topic).WithMany(p => p.VectorChunksRefs)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("vector_chunks_ref_topic_id_fkey");
        });

        modelBuilder.Entity<VwSessionAccuracy>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_session_accuracy");

            entity.Property(e => e.PctAcierto).HasColumnName("pct_acierto");
            entity.Property(e => e.PreguntasResueltas).HasColumnName("preguntas_resueltas");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
