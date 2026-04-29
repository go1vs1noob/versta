FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY global.json ./
COPY src/backend/VerstaApp.Domain/VerstaApp.Domain.csproj src/backend/VerstaApp.Domain/
COPY src/backend/VerstaApp.Application/VerstaApp.Application.csproj src/backend/VerstaApp.Application/
COPY src/backend/VerstaApp.Infrastructure/VerstaApp.Infrastructure.csproj src/backend/VerstaApp.Infrastructure/
COPY src/backend/VerstaApp.Api/VerstaApp.Api.csproj src/backend/VerstaApp.Api/

RUN dotnet restore src/backend/VerstaApp.Api/VerstaApp.Api.csproj

COPY src/backend/ src/backend/
RUN dotnet publish src/backend/VerstaApp.Api/VerstaApp.Api.csproj -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /publish ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "VerstaApp.Api.dll"]
