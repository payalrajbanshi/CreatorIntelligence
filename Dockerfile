
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /app

# Copy project source
COPY src/ ./src/

# Restore API dependencies
RUN dotnet restore src/CreatorIntelligence.API/CreatorIntelligence.API.csproj

# Publish API
RUN dotnet publish src/CreatorIntelligence.API/CreatorIntelligence.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "CreatorIntelligence.API.dll"]
