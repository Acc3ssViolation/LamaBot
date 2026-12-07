# LamaBot 

[![CodeQL](https://github.com/Acc3ssViolation/LamaBot/actions/workflows/github-code-scanning/codeql/badge.svg)](https://github.com/Acc3ssViolation/LamaBot/actions/workflows/github-code-scanning/codeql) [![Test and build containers](https://github.com/Acc3ssViolation/LamaBot/actions/workflows/everything.yml/badge.svg?branch=master)](https://github.com/Acc3ssViolation/LamaBot/actions/workflows/everything.yml)

LamaBot is a Discord bot written in .NET which contains various features I've found useful over the years.

## Usage with Docker Compose

1. Make sure you have a Discord API token for a Discord Application, your LamaBot instance will use this to authenticate with Discord.
2. Use the `compose.yaml` file included in the repo.
3. Create a `.env` file containing `DISCORD_TOKEN`, which is your Discord Application's token, in the same folder as your `compose.yaml`.
4. Run `docker compose up -d` and the bot should start.
5. Open a DM with the bot, type `!bot instances` to get the bot's instance name.
6. Type `!bot enable <instance> <guildId>` to allow the bot to respond to the server you want to add it to.
7. Invite the bot to the server, make sure it has the required permissions (I have no idea which ones those are).
