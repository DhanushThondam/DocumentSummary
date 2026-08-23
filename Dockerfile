FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["DocumentSummary.Server/DocumentSummary.Server.csproj", "DocumentSummary.Server/"]
RUN dotnet restore "DocumentSummary.Server/DocumentSummary.Server.csproj"

COPY . .
WORKDIR "/src/DocumentSummary.Server"
RUN dotnet publish "DocumentSummary.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:BuildProjectReferences=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
# Disabled file watcher in Docker to prevent exit status 139
ENV DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false
ENV DOTNET_USE_POLLING_FILE_WATCHER=true

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DocumentSummary.Server.dll"]