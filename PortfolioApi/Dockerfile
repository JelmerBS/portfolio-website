# ===== Fase 1: bouwen met de .NET SDK =====
# Bouwcontext = de hoofdmap van de repository (zie compose.yaml en de workflow).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Eerst alleen het projectbestand kopiëren en de packages ophalen.
# Docker onthoudt deze laag, dus een codewijziging hoeft niet alles opnieuw te downloaden.
COPY PortfolioApi/PortfolioApi.csproj PortfolioApi/
RUN dotnet restore PortfolioApi/PortfolioApi.csproj

# Daarna de rest van de code en publiceren naar /out.
COPY PortfolioApi/ PortfolioApi/
RUN dotnet publish PortfolioApi/PortfolioApi.csproj -c Release -o /out /p:UseAppHost=false

# ===== Fase 2: alleen de runtime, zonder bouwgereedschap =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .

# De API luistert in de container op poort 8080.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Niet als root draaien.
USER $APP_UID
ENTRYPOINT ["dotnet", "PortfolioApi.dll"]
