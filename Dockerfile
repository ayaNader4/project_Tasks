FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/ProjectManagement.API/ProjectManagement.API.csproj", "ProjectManagement.API/"]
COPY ["src/ProjectManagement.Application/ProjectManagement.Application.csproj", "ProjectManagement.Application/"]
COPY ["src/ProjectManagement.Domain/ProjectManagement.Domain.csproj", "ProjectManagement.Domain/"]
COPY ["src/ProjectManagement.Infrastructure/ProjectManagement.Infrastructure.csproj", "ProjectManagement.Infrastructure/"]
RUN dotnet restore "ProjectManagement.API/ProjectManagement.API.csproj"

COPY src/ .
WORKDIR "/src/ProjectManagement.API"
RUN dotnet build "ProjectManagement.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ProjectManagement.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProjectManagement.API.dll"]
