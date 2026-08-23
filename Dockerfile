FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY ["DocumentSummary.Server/DocumentSummary.Server.csproj", "DocumentSummary.Server/"]
RUN dotnet restore "DocumentSummary.Server/DocumentSummary.Server.csproj"

# Copy all source files and publish release
COPY . .
WORKDIR "/src/DocumentSummary.Server"
RUN dotnet publish "DocumentSummary.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Production runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DocumentSummary.Server.dll"]