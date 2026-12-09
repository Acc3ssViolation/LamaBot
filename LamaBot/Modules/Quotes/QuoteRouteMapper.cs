using Discord.WebSocket;
using LamaBot.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Quotes
{
    public partial class QuoteRouteMapper : IRouteMapper
    {
        public void Map(WebApplication app)
        {
            var group = app.MapGroup("api/v1/quote").WithTags("Quotes");

            var readerPolicy = new AuthorizationPolicyBuilder().RequireRole(WebRoles.QuoteReader).Build();

            group.MapGet("/{guildId}", GetQuotesAsync).RequireAuthorization(readerPolicy);
        }

        private static async Task<Results<Ok<List<Quote>>, ForbidHttpResult>> GetQuotesAsync(ulong guildId, ClaimsPrincipal user, IQuoteRepository repository, IDiscordFacade discord, CancellationToken cancellationToken)
        {
            if (!user.IsAuthorizedForGuild(guildId))
                return TypedResults.Forbid();

            var quotes = await repository.GetQuotesAsync(guildId, cancellationToken);

            var client = discord.Client;
            for (var i = 0; i < quotes.Count; i++)
            {
                var quote = quotes[i];
                quotes[i] = ResolveReferences(quote, client);
            }

            return TypedResults.Ok(quotes);
        }

        private static Quote ResolveReferences(Quote quote, DiscordSocketClient client)
        {
            var guild = client.GetGuild(quote.GuildId);
            if (guild == null)
                return quote;

            var content = UserRefRegex().Replace(quote.Content, (match) =>
            {
                var userId = ulong.Parse(match.Groups[1].ValueSpan);
                var user = guild.GetUser(userId);
                if (user != null)
                    return $"@{user.DisplayName}";
                return match.Value;
            });
            content = ChannelRefRegex().Replace(content, (match) =>
            {
                var channelId = ulong.Parse(match.Groups[1].ValueSpan);
                var channel = guild.GetChannel(channelId);
                if (channel != null)
                    return $"#{channel.Name}";
                return match.Value;
            });

            SocketGuildUser? user = null;
            if (quote.UserId != 0)
                user = guild.GetUser(quote.UserId);

            if (user == null)
                user = guild.ResolveUser(quote.UserName);

            var username = user?.DisplayName ?? quote.UserName;
            return quote with { Content = content, UserName = username, UserId = user?.Id ?? quote.UserId };
        }

        [GeneratedRegex("<@(\\d+)>")]
        private static partial Regex UserRefRegex();
        [GeneratedRegex("<#(\\d+)>")]
        private static partial Regex ChannelRefRegex();
    }
}
