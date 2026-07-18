# ---- Build stage: compile & publish with the .NET SDK ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ParticipantsApp.csproj ./
RUN dotnet restore ParticipantsApp.csproj

COPY . ./
RUN dotnet publish ParticipantsApp.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage: small ASP.NET runtime image ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# The app listens on plain HTTP :8080 inside the container.
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "ParticipantsApp.dll"]
