FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["C3.Core/C3.Core.csproj", "C3.Core/"]
COPY ["C3.Infrastructure/C3.Infrastructure.csproj", "C3.Infrastructure/"]
COPY ["C3.Application/C3.Application.csproj", "C3.Application/"]
COPY ["C3.Api/C3.Api.csproj", "C3.Api/"]

RUN dotnet restore "C3.Api/C3.Api.csproj"

COPY . .
RUN dotnet publish "C3.Api/C3.Api.csproj" -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "C3.Api.dll"]
