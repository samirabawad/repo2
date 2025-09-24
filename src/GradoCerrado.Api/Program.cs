using GradoCerrado.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Configuración MÍNIMA de Swagger para evitar errores
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "GradoCerrado API", Version = "v1" });
    
    // Configuración muy básica para evitar errores
    c.CustomSchemaIds(type => type.FullName?.Replace("+", "."));
    
    // Ignorar tipos problemáticos temporalmente
    c.SchemaFilter<IgnoreProblematicTypesFilter>();
});

// Agregar servicios de infraestructura
builder.Services.AddInfrastructure(builder.Configuration);

// Configurar CORS para desarrollo
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GradoCerrado API v1");
        c.RoutePrefix = "swagger";
    });
}

// Página de inicio
app.MapGet("/", () => Results.Json(new { 
    message = "🎓 GradoCerrado API está funcionando correctamente",
    version = "1.0",
    swagger = "/swagger",
    endpoints = new {
        test = "/api/Test/test-entities",
        weather = "/weatherforecast",
        chat = "/api/Chat/message-simple",
        documents = "/api/Document/status"
    }
}));

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Endpoint de prueba
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

// Filtro para evitar tipos problemáticos en Swagger
public class IgnoreProblematicTypesFilter : Swashbuckle.AspNetCore.SwaggerGen.ISchemaFilter
{
    public void Apply(Microsoft.OpenApi.Models.OpenApiSchema schema, Swashbuckle.AspNetCore.SwaggerGen.SchemaFilterContext context)
    {
        var typeNamespace = context.Type.Namespace ?? "";
        
        // Ignorar tipos problemáticos específicos
        if (typeNamespace.Contains("Models") && context.Type.Name.Contains("Partial"))
        {
            schema.Type = "object";
            schema.Properties?.Clear();
        }
    }
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}