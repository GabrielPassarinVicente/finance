FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY FinanceFlow.Domain/FinanceFlow.Domain.csproj FinanceFlow.Domain/
COPY FinanceFlow.Application/FinanceFlow.Application.csproj FinanceFlow.Application/
COPY FinanceFlow.Infrastructure/FinanceFlow.Infrastructure.csproj FinanceFlow.Infrastructure/
COPY FinanceFlow.API/FinanceFlow.API.csproj FinanceFlow.API/
RUN dotnet restore FinanceFlow.API/FinanceFlow.API.csproj

COPY . .
RUN dotnet publish FinanceFlow.API/FinanceFlow.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinanceFlow.API.dll"]
