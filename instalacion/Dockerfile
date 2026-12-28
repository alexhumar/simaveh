# Imagen de SiMaVeh instalado: la API sirve tambien el front compilado (wwwroot), en un solo puerto.
# La construye instalar.ps1, con el repositorio de la API como contexto y el del front como contexto "front".

FROM node:26-slim AS front
WORKDIR /front
COPY --from=front-fuente package.json package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY --from=front-fuente . .
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
ARG COMMIT=
WORKDIR /fuente
# Primero solo los proyectos: mientras no cambien, la descarga de paquetes sale de la cache.
COPY Directory.Build.props ./
COPY SiMaVeh.Api/SiMaVeh.Api.csproj SiMaVeh.Api/
COPY SiMaVeh.DataAcces/SiMaVeh.DataAccess.csproj SiMaVeh.DataAcces/
COPY SiMaVeh.Domain/SiMaVeh.Domain.csproj SiMaVeh.Domain/
RUN dotnet restore SiMaVeh.Api/SiMaVeh.Api.csproj
COPY SiMaVeh.Api SiMaVeh.Api
COPY SiMaVeh.DataAcces SiMaVeh.DataAcces
COPY SiMaVeh.Domain SiMaVeh.Domain
RUN dotnet publish SiMaVeh.Api/SiMaVeh.Api.csproj -c Release -o /publicado --no-restore --nologo -v quiet -p:NoWarn=CS1591 -p:SourceRevisionId=${COMMIT}

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=api /publicado .
COPY --from=front /front/dist/simaveh-ui/browser wwwroot
# Unica carpeta en la que escribe la API, que corre sin privilegios.
RUN mkdir logs && chown $APP_UID logs
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "SiMaVeh.Api.dll"]
