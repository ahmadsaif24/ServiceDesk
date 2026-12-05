# Stage 1: Build the React frontend
FROM node:24 AS frontend-build

WORKDIR /src

COPY ServiceDesk.Client/ ./ServiceDesk.Client/

WORKDIR /src/ServiceDesk.Client

RUN npm ci
RUN npm run build


# Stage 2: Build and publish the .NET backend
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build

WORKDIR /src

COPY global.json ./
COPY ServiceDesk.Api/ ./ServiceDesk.Api/

COPY --from=frontend-build /src/ServiceDesk.Api/wwwroot/ ./ServiceDesk.Api/wwwroot/

RUN dotnet restore ServiceDesk.Api/ServiceDesk.Api.csproj

RUN dotnet publish ServiceDesk.Api/ServiceDesk.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish


# Stage 3: Create the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=backend-build /app/publish/ ./

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "ServiceDesk.Api.dll"]