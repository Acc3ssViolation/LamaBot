FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS build
WORKDIR /app

# Copy everything
COPY . ./
# Restore as distinct layers
RUN dotnet restore
# Build and publish a release
RUN dotnet publish ./LamaBot/LamaBot.csproj --no-restore --self-contained --runtime linux-musl-x64 --configuration Release --output ./out/

FROM mcr.microsoft.com/dotnet/runtime-deps:11.0-alpine-extra
WORKDIR /app
COPY --from=build /app/out/ .
ENTRYPOINT [ "./LamaBot" ]

EXPOSE 9000
