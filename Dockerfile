FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["PrimeAPI/PrimeAPI.csproj", "PrimeAPI/"]
COPY ["PrimeLedger.Shared/PrimeLedger.Shared.csproj", "PrimeLedger.Shared/"]
RUN dotnet restore "PrimeAPI/PrimeAPI.csproj"

COPY . .
RUN dotnet publish "PrimeAPI/PrimeAPI.csproj" \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "PrimeAPI.dll"]
