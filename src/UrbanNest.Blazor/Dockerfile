FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/UrbanNest.Blazor/UrbanNest.Blazor.csproj src/UrbanNest.Blazor/
RUN dotnet restore src/UrbanNest.Blazor/UrbanNest.Blazor.csproj

COPY src/UrbanNest.Blazor/ src/UrbanNest.Blazor/
WORKDIR /src/src/UrbanNest.Blazor
RUN dotnet publish UrbanNest.Blazor.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "UrbanNest.Blazor.dll"]
