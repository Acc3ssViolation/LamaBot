FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /App

# Copy everything
COPY . ./
# Restore as distinct layers
RUN dotnet restore
# Build and publish a release
RUN dotnet publish ./LamaBot/LamaBot.csproj --no-restore --self-contained --runtime linux-x64 --configuration Release --output ./out/

FROM mcr.microsoft.com/dotnet/runtime-deps:11.0
WORKDIR /App
COPY --from=build /App/out/ .
ENTRYPOINT [ "./LamaBot" ]

EXPOSE 9000
