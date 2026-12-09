FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AmericanAirlines.FleetManagement.u12345/AmericanAirlines.FleetManagement.u12345.csproj", "AmericanAirlines.FleetManagement.u12345/"]
RUN dotnet restore "AmericanAirlines.FleetManagement.u12345/AmericanAirlines.FleetManagement.u12345.csproj"
COPY . .
WORKDIR "/src/AmericanAirlines.FleetManagement.u12345"
RUN dotnet build "./AmericanAirlines.FleetManagement.u12345.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AmericanAirlines.FleetManagement.u12345.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AmericanAirlines.FleetManagement.u12345.dll"]
