FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Customers.Api/Customers.Api.csproj", "src/Customers.Api/"]
RUN dotnet restore "src/Customers.Api/Customers.Api.csproj"

COPY src/Customers.Api/ src/Customers.Api/
RUN dotnet publish "src/Customers.Api/Customers.Api.csproj" -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
USER app

ENTRYPOINT ["dotnet", "Customers.Api.dll"]
