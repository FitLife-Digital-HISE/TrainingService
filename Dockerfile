FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /app

COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app/published-app

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

# Install certificate support
RUN apk add --no-cache ca-certificates

COPY --from=build /app/published-app /app

EXPOSE 8080

ENTRYPOINT ["sh", "-c", "update-ca-certificates && exec dotnet /app/TrainingService.dll"]