FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/ContainerLearning.Api/ContainerLearning.Api.csproj", "src/ContainerLearning.Api/"]
RUN dotnet restore "src/ContainerLearning.Api/ContainerLearning.Api.csproj"

COPY . .
RUN dotnet publish "src/ContainerLearning.Api/ContainerLearning.Api.csproj" -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
USER app

ENTRYPOINT ["dotnet", "ContainerLearning.Api.dll"]
