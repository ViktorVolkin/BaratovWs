FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY ["CommunicationService/CommunicationService.csproj", "CommunicationService/"]
COPY ["Contracts/Contracts.csproj", "Contracts/"]

RUN dotnet restore "CommunicationService/CommunicationService.csproj"

COPY CommunicationService/ CommunicationService/
COPY Contracts/ Contracts/

COPY CommunicationService/Infrastructure/Data/Migrations/ CommunicationService/Infrastructure/Data/Migrations/

WORKDIR "/src/CommunicationService"
RUN dotnet publish "CommunicationService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "CommunicationService.dll"]