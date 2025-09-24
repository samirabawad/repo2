# Dependencias del proyecto
- .NET 9.0
- OpenAI 2.4.0
- Docker Desktop
- VS Code con Dev Containers

# Instalación
1. Clonar repo
2. Abrir en Dev Container
3. `dotnet restore`

# API OPEN AI 

Crear pagina en GradoCerrado.Api 
appsettings.Development.json
y pegar esto y agregar la api

{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "OpenAI": {
    "ApiKey": ""
  },

  "Qdrant": {
    "Url": "",
    "ApiKey": "",
    "CollectionName": "legal_documents",
    "VectorSize": 1536,
    "Distance": "Cosine"
  }
}
