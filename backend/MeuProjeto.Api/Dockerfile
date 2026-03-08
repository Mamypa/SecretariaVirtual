FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ./MeuProjeto.Api/MeuProjeto.Api.csproj MeuProjeto.Api/
COPY ./MeuProjeto.Domain/MeuProjeto.Domain.csproj MeuProjeto.Domain/
COPY ./MeuProjeto.Application/MeuProjeto.Application.csproj MeuProjeto.Application/
COPY ./MeuProjeto.Infrastructure/MeuProjeto.Infrastructure.csproj MeuProjeto.Infrastructure/
RUN dotnet restore MeuProjeto.Api/MeuProjeto.Api.csproj
COPY ./MeuProjeto.Domain MeuProjeto.Domain/
COPY ./MeuProjeto.Application MeuProjeto.Application/
COPY ./MeuProjeto.Infrastructure MeuProjeto.Infrastructure/
COPY ./MeuProjeto.Api MeuProjeto.Api/
RUN dotnet publish MeuProjeto.Api/MeuProjeto.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MeuProjeto.Api.dll"]
