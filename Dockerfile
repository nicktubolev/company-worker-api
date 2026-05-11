FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/CompanyWorkerApi.Api/CompanyWorkerApi.Api.csproj", "CompanyWorkerApi.Api/"]
COPY ["src/CompanyWorkerApi.Model/CompanyWorkerApi.Model.csproj", "CompanyWorkerApi.Model/"]
COPY ["src/CompanyWorkerApi.Orchestrator/CompanyWorkerApi.Orchestrator.csproj", "CompanyWorkerApi.Orchestrator/"]
COPY ["src/CompanyWorkerApi.Dal/CompanyWorkerApi.Dal.csproj", "CompanyWorkerApi.Dal/"]
COPY ["src/CompanyWorkerApi.Platform/CompanyWorkerApi.Platform.csproj", "CompanyWorkerApi.Platform/"]
RUN dotnet restore "CompanyWorkerApi.Api/CompanyWorkerApi.Api.csproj"
COPY src/ .
WORKDIR "/src/CompanyWorkerApi.Api"
RUN dotnet build "CompanyWorkerApi.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CompanyWorkerApi.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "CompanyWorkerApi.Api.dll"]
