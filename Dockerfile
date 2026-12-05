FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS build
WORKDIR /app

# Copy everything
COPY . ./
# Restore as distinct layers
RUN dotnet restore
# Build and publish a release
RUN dotnet publish ./LamaBot/LamaBot.csproj --no-restore --self-contained --runtime linux-musl-x64 --configuration Release --output ./out/

# Create runtime image
FROM amd64/alpine:3.25

ENV \
    # UID of the non-root user 'app'
    APP_UID=1654 \
    # Configure web servers to bind to port 8080 when present
    ASPNETCORE_HTTP_PORTS=8080 \
    # Enable detection of running in a container
    DOTNET_RUNNING_IN_CONTAINER=true

RUN apk add --upgrade --no-cache \
        ca-certificates-bundle \
        \
        # .NET dependencies
        icu-data-full \
        icu-libs \
        libgcc \
        libssl3 \
        libstdc++ \
        tzdata \
        \
        # manually update zlib from alpine base image
        zlib

# Create a non-root user and group
RUN addgroup \
        --gid=$APP_UID \
        app \
    && adduser \
        --uid=$APP_UID \
        --ingroup=app \
        --disabled-password \
        app
        
# Install our application
WORKDIR /app
COPY --from=build /app/out/ .
ENTRYPOINT [ "./LamaBot" ]
EXPOSE 9000
