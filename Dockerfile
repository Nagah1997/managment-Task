
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0.428 AS build

WORKDIR /source

# Copy all source files
COPY . .

# Restore dependencies
RUN dotnet restore src/API/4EPlatform-API-Task/4EPlatform-API-Task.csproj

# Publish API
WORKDIR /source/src/API/4EPlatform-API-Task

RUN dotnet publish 4EPlatform-API-Task.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "4EPlatform-API-Task.dll"]
