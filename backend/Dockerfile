FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY D28.Dominio/D28.Dominio.csproj D28.Dominio/
COPY D28.Aplicacao/D28.Aplicacao.csproj D28.Aplicacao/
COPY D28.Infraestrutura/D28.Infraestrutura.csproj D28.Infraestrutura/
COPY D28.API/D28.API.csproj D28.API/
RUN dotnet restore D28.API/D28.API.csproj

COPY D28.Dominio/ D28.Dominio/
COPY D28.Aplicacao/ D28.Aplicacao/
COPY D28.Infraestrutura/ D28.Infraestrutura/
COPY D28.API/ D28.API/
RUN dotnet publish D28.API/D28.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV PORT=10000
EXPOSE 10000

COPY --from=build /app/publish .
ENTRYPOINT ["sh", "-c", "dotnet D28.API.dll --urls http://+:${PORT:-10000}"]
