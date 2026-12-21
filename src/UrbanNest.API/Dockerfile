FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/UrbanNest.API/UrbanNest.API.csproj src/UrbanNest.API/
RUN dotnet restore src/UrbanNest.API/UrbanNest.API.csproj

COPY src/UrbanNest.API/ src/UrbanNest.API/
WORKDIR /src/src/UrbanNest.API
RUN dotnet publish UrbanNest.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "UrbanNest.API.dll"]
