# syntax=docker/dockerfile:1

# ---- build: SDK completo, só para compilar e publicar ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia só os arquivos de projeto primeiro: o restore fica em cache
# enquanto as dependências não mudarem.
COPY global.json Directory.Build.props DemoCursos.slnx ./
COPY src/Cursos.Dominio/Cursos.Dominio.csproj src/Cursos.Dominio/
COPY src/Cursos.Infra/Cursos.Infra.csproj src/Cursos.Infra/
COPY src/Cursos.Web/Cursos.Web.csproj src/Cursos.Web/
COPY src/Cursos.Dominio/packages.lock.json src/Cursos.Dominio/
COPY src/Cursos.Infra/packages.lock.json src/Cursos.Infra/
COPY src/Cursos.Web/packages.lock.json src/Cursos.Web/
RUN dotnet restore src/Cursos.Web/Cursos.Web.csproj --locked-mode

COPY src/ src/
RUN dotnet publish src/Cursos.Web/Cursos.Web.csproj -c Release -o /app --no-restore

# ---- runtime: só o ASP.NET Core, sem SDK ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Usuário sem privilégios que já vem na imagem oficial.
USER $APP_UID
ENTRYPOINT ["dotnet", "Cursos.Web.dll"]
