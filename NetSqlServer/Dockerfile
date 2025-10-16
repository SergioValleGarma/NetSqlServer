# Fase de construcción
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["NetSqlServer/NetSqlServer.csproj", "NetSqlServer/"]
RUN dotnet restore "NetSqlServer/NetSqlServer.csproj"
COPY . .
WORKDIR "/src/NetSqlServer"
RUN dotnet build "NetSqlServer.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NetSqlServer.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Fase de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NetSqlServer.dll"]