FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Najprej samo csproj, da se restore predpomni, dokler se paketi ne spremenijo.
COPY ClaudeSupportAssistant.API.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
# ScottPlot potrebuje vsaj eno pisavo za napise na grafih.
RUN apt-get update \
    && apt-get install -y --no-install-recommends fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ClaudeSupportAssistant.API.dll"]
