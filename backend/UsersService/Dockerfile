FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY ["UsersService/UsersService.csproj", "UsersService/"]
COPY ["Contracts/Contracts.csproj", "Contracts/"]

RUN dotnet restore "UsersService/UsersService.csproj"

COPY UsersService/ UsersService/
COPY Contracts/ Contracts/

COPY UsersService/Infrastructure/Data/Migrations/ UsersService/Infrastructure/Data/Migrations/

WORKDIR "/src/UsersService"
RUN dotnet publish "UsersService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "UsersService.dll"]