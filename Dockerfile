FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

FROM  mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ./src /src/SarmadMedical.WebApi/

WORKDIR /src/SarmadMedical.WebApi

RUN dotnet restore --force "SarmadMedical.WebApi/SarmadMedical.WebApi.csproj" -v n

RUN dotnet build "SarmadMedical.WebApi/SarmadMedical.WebApi.csproj" -c Release -o "/app/build"

RUN dotnet publish "SarmadMedical.WebApi/SarmadMedical.WebApi.csproj" -c Release -o "/app/publish"

FROM base AS publish

WORKDIR /app/publish

COPY --from=build /app/publish .

RUN rm -rf /etc/localtime
RUN ln -s /usr/share/zoneinfo/Asia/Tehran /etc/localtime

ENTRYPOINT ["dotnet","SarmadMedical.WebApi.dll","--urls=http://0.0.0.0:96"]
