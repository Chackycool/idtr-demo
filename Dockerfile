# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files
COPY ["IDTR.Demo/IDTR.Demo.csproj", "IDTR.Demo/"]
COPY ["IDTR.Demo.Tests/IDTR.Demo.Tests.csproj", "IDTR.Demo.Tests/"]

# Restore dependencies
RUN dotnet restore "IDTR.Demo/IDTR.Demo.csproj"

# Copy all source files
COPY . .

# Build the application
RUN dotnet publish "IDTR.Demo/IDTR.Demo.csproj" -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Install sqlite3 runtime library
RUN apt-get update && apt-get install -y sqlite3 && rm -rf /var/lib/apt/lists/*

# Copy built application
COPY --from=build /app/publish .

# Expose port
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Set production environment
ENV ASPNETCORE_ENVIRONMENT=Production

# Start application
ENTRYPOINT ["dotnet", "IDTR.Demo.dll"]
