using Cronos;
using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using LamaBot.Servers;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Cron
{
    [CommandContextType(InteractionContextType.Guild)]
    [Group("cron", "A wizard is never late, nor is he early, he arrives precisely when he means to.")]
    public class CronInteractionModule : InteractionModuleBase
    {
        private readonly ICronService _cronService;
        private readonly IServerSettings _settings;
        private readonly ICronRepository _cronRepository;
        private readonly ILogger<CronInteractionModule> _logger;

        public CronInteractionModule(ICronService cronService, IServerSettings settings, ICronRepository cronRepository, ILogger<CronInteractionModule> logger)
        {
            _cronService = cronService;
            _settings = settings;
            _cronRepository = cronRepository;
            _logger = logger;
        }

        [RequireUserPermission(GuildPermission.ManageMessages)]
        [SlashCommand("add", "Add a new cron message")]
        public async Task AddMessageAsync(
            [Summary("channel", "The channel in which to schedule the message")] SocketTextChannel channel,
            [Summary("id", "The id of the message, used to refer to it later")] string id,
            [Summary("schedule", "Scheduling, cron syntax")]string schedule,
            [Summary("message", "The message to output")] string message
            )
        {
            var guildId = Context.Interaction.GuildId;
            if (!guildId.HasValue)
            {
                await RespondAsync("This command only be run in a server", ephemeral: true);
                return;
            }

            if (!CronExpression.TryParse(schedule, CronFormat.Standard, out var scheduleExpression))
            {
                await RespondAsync("Invalid cron schedule", ephemeral: true);
                return;
            }

            await DeferAsync(ephemeral: true);

            try
            {
                var cronMessage = new CronMessage(guildId.Value, channel.Id, id, scheduleExpression, message);
                cronMessage = await _cronRepository.AddMessageAsync(cronMessage);
                await ModifyOriginalResponseAsync((msg) =>
                {
                    msg.Content = $"Added cron message `{cronMessage.Id}`";
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add cron message");
                await this.OnDeferredErrorAsync(ex).ConfigureAwait(false);
            }
        }

        [RequireUserPermission(GuildPermission.ManageMessages)]
        [SlashCommand("list", "List all configured cron messages")]
        public async Task ListMessagesAsync()
        {
            var guildId = Context.Interaction.GuildId;
            if (!guildId.HasValue)
            {
                await RespondAsync("This command only be run in a server", ephemeral: true);
                return;
            }

            await DeferAsync(ephemeral: true);

            try
            {
                var messages = await _cronRepository.GetMessagesAsync(guildId.Value);
                // TODO: There is a max of 25 fields we can output in a single Embed, make sure we don't go over that
                await ModifyOriginalResponseAsync((msg) =>
                {
                    var embed = new EmbedBuilder()
                        .WithTitle("Configured messages");
                    foreach (var message in messages)
                        embed.AddField(message.Id, $"<#{message.ChannelId}> `{message.Schedule}` \"{message.Message}\"");

                    msg.Embed = embed.Build();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete cron message");
                await this.OnDeferredErrorAsync(ex).ConfigureAwait(false);
            }
        }

        [RequireUserPermission(GuildPermission.ManageMessages)]
        [SlashCommand("delete", "Delete a cron message")]
        public async Task DeleteMessageAsync(
            [Summary("id", "The id of the message to delete")] string id
            )
        {
            var guildId = Context.Interaction.GuildId;
            if (!guildId.HasValue)
            {
                await RespondAsync("This command only be run in a server", ephemeral: true);
                return;
            }

            await DeferAsync(ephemeral: true);

            try
            {
                var deleted = await _cronRepository.DeleteMessageAsync(guildId.Value, id);
                await ModifyOriginalResponseAsync((msg) =>
                {
                    if (deleted)
                        msg.Content = $"Deleted cron message `{id}`";
                    else
                        msg.Content = $"Could not find cron message `{id}`";
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete cron message");
                await this.OnDeferredErrorAsync(ex).ConfigureAwait(false);
            }
        }

        [RequireOwner()]
        [SlashCommand("timezone", "Set the timezone in which to perform cron actions")]
        public async Task SetTimezoneAsync([Summary("id", "The id of the timezone to use"), Autocomplete(typeof(TimezoneAutocompleteHandler))] string timezoneId)
        {
            timezoneId = timezoneId.Trim();
            await DeferAsync(ephemeral: true);

            await _settings.SetSettingAsync(CronSettings.GlobalGuildId, CronSettings.CronTimezone, timezoneId);

            _cronService.Refresh();

            await ModifyOriginalResponseAsync((msg) =>
            {
                msg.Content = $"Cron timezone updated to `{timezoneId}`";
            });
        }
    }

    public class TimezoneAutocompleteHandler : CachedAutocompleteHandler
    {
        protected override TimeSpan CacheLifetime => TimeSpan.FromDays(1);

        public TimezoneAutocompleteHandler(IMemoryCache cache) : base(cache)
        {
        }

        protected override Task<List<string>> GetOptionsAsync(CancellationToken cancellationToken)
        {
            var timezoneIds = TimeZoneInfo.GetSystemTimeZones().Select(t => t.Id).ToList();
            return Task.FromResult(timezoneIds);
        }
    }
}
