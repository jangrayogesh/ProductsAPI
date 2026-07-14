FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ProductsAPI.API/ProductsAPI.API.csproj", "src/ProductsAPI.API/"]
COPY ["src/ProductsAPI.Application/ProductsAPI.Application.csproj", "src/ProductsAPI.Application/"]
COPY ["src/ProductsAPI.Domain/ProductsAPI.Domain.csproj", "src/ProductsAPI.Domain/"]
COPY ["src/ProductsAPI.Infrastructure/ProductsAPI.Infrastructure.csproj", "src/ProductsAPI.Infrastructure/"]
RUN dotnet restore "src/ProductsAPI.API/ProductsAPI.API.csproj"
COPY . .
WORKDIR "/src/src/ProductsAPI.API"
RUN dotnet build "ProductsAPI.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ProductsAPI.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductsAPI.API.dll"]
