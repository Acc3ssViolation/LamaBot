using Discord.Commands;
using LamaBot.Servers;
using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LamaBot.Modules.Bot
{
    [Group("bot")]
    public class BotTextModule : ModuleBase<SocketCommandContext>
    {
        private readonly IServerSettings _serverSettings;

        public BotTextModule(IServerSettings serverSettings)
        {
            _serverSettings = serverSettings ?? throw new ArgumentNullException(nameof(serverSettings));
        }

        [RequireOwner]
        [Command("instances")]
        public async Task GetInfoAsync()
        {
            await ReplyAsync($"Instance `{GetInstanceName()}`");
        }

        [RequireOwner]
        [Command("enable")]
        [Summary("Enable a server")]
        public async Task EnableServerAsync(string instance, ulong guildId)
        {
            if (instance != GetInstanceName())
                return;

            await _serverSettings.EnableServerAsync(guildId);
            await ReplyAsync($"Enabled server `{guildId}` on instance `{instance}`");
        }

        [RequireOwner]
        [Command("disable")]
        [Summary("Disable a server")]
        public async Task DisableServerAsync(string instance, ulong guildId)
        {
            if (instance != GetInstanceName())
                return;

            await _serverSettings.DisableServerAsync(guildId);
            await ReplyAsync($"Disabled server `{guildId}` on instance `{instance}`");
        }

        [RequireOwner]
        [Command("list")]
        [Summary("List servers registered on each instance")]
        public async Task ListerversAsync(string? instance = null)
        {
            if (instance != null && instance != GetInstanceName())
                return;

            var allSettings = await _serverSettings.GetSettingsAsync();
            var sb = new StringBuilder();
            sb.Append("Servers enabled on instance `");
            sb.Append(GetInstanceName());
            sb.AppendLine("`");
            foreach (var setting in allSettings)
            {
                if (setting.Code == "enabled")
                {
                    sb.Append('`');
                    sb.Append(setting.GuildId);
                    sb.Append('`');
                    var guild = Context.Client.Guilds.FirstOrDefault(g => g.Id == setting.GuildId);
                    if (guild != null)
                        sb.Append(' ').Append(guild.Name);
                    sb.AppendLine();
                }
            }
            await ReplyAsync(sb.ToString());
        }

        private static string GetInstanceName()
            => Dns.GetHostName();
    }
}
