
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["DesafioSprint03_Web.csproj", "./"]
RUN dotnet restore "DesafioSprint03_Web.csproj"

COPY . .
RUN dotnet publish "DesafioSprint03_Web.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DesafioSprint03_Web.dll"]
