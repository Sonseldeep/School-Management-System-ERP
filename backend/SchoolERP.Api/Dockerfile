FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SchoolERP.Api/SchoolERP.Api.csproj", "SchoolERP.Api/"]
COPY ["SchoolERP.Application/SchoolERP.Application.csproj", "SchoolERP.Application/"]
COPY ["SchoolERP.Domain/SchoolERP.Domain.csproj", "SchoolERP.Domain/"]
COPY ["SchoolERP.Contracts/SchoolERP.Contracts.csproj", "SchoolERP.Contracts/"]
COPY ["SchoolERP.Infrastructure/SchoolERP.Infrastructure.csproj", "SchoolERP.Infrastructure/"]
RUN dotnet restore "SchoolERP.Api/SchoolERP.Api.csproj"
COPY . .
WORKDIR "/src/SchoolERP.Api"
RUN dotnet build "./SchoolERP.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./SchoolERP.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SchoolERP.Api.dll"]
