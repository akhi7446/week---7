# Use .NET 8 SDK to build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["StudentWebApi.csproj", "./"]
RUN dotnet restore "StudentWebApi.csproj"
COPY . .
RUN dotnet build "StudentWebApi.csproj" -c Release -o /app/build
RUN dotnet publish "StudentWebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use .NET 8 ASP.NET runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StudentWebApi.dll"]
