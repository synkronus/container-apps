FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PoliMarket.API/PoliMarket.API.csproj", "PoliMarket.API/"]
COPY ["PoliMarket.Models/PoliMarket.Models.csproj", "PoliMarket.Models/"]
COPY ["PoliMarket.Components.Products/PoliMarket.Components.Products.csproj", "PoliMarket.Components.Products/"]
COPY ["PoliMarket.Components.Infrastructure/PoliMarket.Components.Infrastructure.csproj", "PoliMarket.Components.Infrastructure/"]
RUN dotnet restore "PoliMarket.API/PoliMarket.API.csproj"
COPY . .
WORKDIR "/src/PoliMarket.API"
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5001
ENTRYPOINT ["dotnet", "PoliMarket.API.dll"]
