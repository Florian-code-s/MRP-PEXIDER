# MRP – Media Ratings Platform

SWEN1 project: REST backend in C# / .NET using `HttpListener` (no web framework) and PostgreSQL in Docker.

**GitHub:** https://github.com/Florian-code-s/MRP-PEXIDER

## Run

```powershell
docker compose up -d
dotnet run --project src/MRP
```

The server listens on `http://localhost:8080/api`.

## Test

Import `postman/MRP_Intermediate.postman_collection.json` into Postman and run the whole collection.

## Documentation

See [docs/protocol.md](docs/protocol.md) for project structure, technical decisions, problems and time tracking.

## AI usage

This project was built together with locally run Qwen LLM (https://github.com/QwenLM).
