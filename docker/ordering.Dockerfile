# syntax=docker/dockerfile:1.7
# DDDJNet Ordering Service — standalone microservice

ARG DOTNET_VERSION=10.0
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src

COPY . .
RUN dotnet publish src/DDDJNet.Api/DDDJNet.Api.csproj \
    -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION}-alpine
WORKDIR /app
RUN addgroup -S dddjnet && adduser -S dddjnet -G dddjnet
USER dddjnet
COPY --from=build --chown=dddjnet:dddjnet /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DDDJNet.Api.dll"]
