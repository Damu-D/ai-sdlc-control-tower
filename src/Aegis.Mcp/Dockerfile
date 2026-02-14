FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Aegis.sln", "./"]
COPY ["Aegis.Api/Aegis.Api.csproj", "Aegis.Api/"]
COPY ["Aegis.Mcp/Aegis.Mcp.csproj", "Aegis.Mcp/"]
COPY ["Aegis.Application/Aegis.Application.csproj", "Aegis.Application/"]
COPY ["Aegis.Domain/Aegis.Domain.csproj", "Aegis.Domain/"]
COPY ["Aegis.Infrastructure/Aegis.Infrastructure.csproj", "Aegis.Infrastructure/"]
COPY ["Aegis.Worker/Aegis.Worker.csproj", "Aegis.Worker/"]
RUN dotnet restore "Aegis.Mcp/Aegis.Mcp.csproj"
COPY . .
WORKDIR "/src/Aegis.Mcp"
RUN dotnet build "Aegis.Mcp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Aegis.Mcp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Aegis.Mcp.dll"]
