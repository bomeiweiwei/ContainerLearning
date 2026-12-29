FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Products.Api/Products.Api.csproj", "src/Products.Api/"]
RUN dotnet restore "src/Products.Api/Products.Api.csproj"

COPY src/Products.Api/ src/Products.Api/
RUN dotnet publish "src/Products.Api/Products.Api.csproj" -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
USER app

ENTRYPOINT ["dotnet", "Products.Api.dll"]
