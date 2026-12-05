FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /App

# Copy everything
COPY . ./
# Restore as distinct layers
RUN dotnet restore
# Build and publish a release
RUN dotnet publish ./LamaBot/LamaBot.csproj --no-restore --output ./out/

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /App
COPY --from=build /App/out/ .
ENTRYPOINT [ "dotnet", "LamaBot.dll" ]

EXPOSE 9000
