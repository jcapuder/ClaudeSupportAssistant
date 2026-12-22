# ClaudeSupportAssistant.API

ASP.NET Core Web API (.NET 10, controllerji), ScottPlot za grafe.

## Ukazi

- Gradnja: `dotnet build ClaudeSupportAssistant.API`
- Testi: `dotnet test ClaudeSupportAssistant.Tests`
- Zagon: `dotnet run --project ClaudeSupportAssistant.API`
- Docker: `docker compose watch` (http://localhost:5115)
- Ročni preizkusi: `ClaudeSupportAssistant.API/ClaudeSupportAssistant.API.http`

## Arhitektura

- Controller → Service → Repository; servisi in repozitoriji imajo vmesnike.
- Controllerji so tanki, brez poslovne logike in `try/catch`.
- Poslovna pravila so v domenskem modelu (`Ticket`), ne v servisih.
- API vrača DTO-je, nikoli domenskih modelov. Preslikava je v `FromModel`, brez AutoMapperja.
- Registracije so v `ServiceCollectionExtensions`, ne v `Program.cs`.

## Napake in validacija

- Pričakovane napake dedujejo iz `AppException`. Sporočilo vidi klient, zato ne sme vsebovati internih podrobnosti.
- V HTTP odgovor jih pretvori samo `GlobalExceptionHandler`. Nepričakovane napake vrnejo 500 brez podrobnosti.
- Validacija: DataAnnotations; za pravila čez več polj `IValidatableObject`.

## Slog

- Primarni konstruktorji za DI, `record` za DTO-je, `sealed` za servise, file-scoped namespace.
- `CancellationToken` skozi vse async klice.
- Čas prek `TimeProvider`, nikoli `DateTime.Now` ali `DateTime.UtcNow`.
- Logiranje z `ILogger` in predlogami sporočil, brez interpolacije nizov.
- Komentarji in sporočila v slovenščini, imena v kodi v angleščini.
- Komentar pojasni zakaj, ne kaj.
- Endpointi imajo XML povzetek in `ProducesResponseType`.

## Testi

- xUnit + Moq, v ločenem projektu `ClaudeSupportAssistant.Tests`.
- Imena: `Metoda_ShouldRezultat_WhenPogoj`, npr. `GetByIdAsync_ShouldThrow_WhenNotFound`.
- Pokrij uspešno pot in vsako pričakovano izjemo.
- Testni podatki so v skupnih razredih (`ObjectExamples`).
