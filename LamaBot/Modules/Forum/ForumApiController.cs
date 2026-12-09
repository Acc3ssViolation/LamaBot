using LamaBot.Modules.Quotes;
using LamaBot.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Forum
{
    public record ForumChannel(ulong Id, string Name, DateTimeOffset CreatedAt, List<ForumThread> Threads);

    public record ForumThread(ulong Id, string Name, DateTimeOffset CreatedAt, bool Archived);

    public class ForumRouteMapper : IRouteMapper
    {
        public void Map(WebApplication app)
        {
            var group = app.MapGroup("api/v1/forum").WithTags("Forums");

            var readerPolicy = new AuthorizationPolicyBuilder().RequireRole(WebRoles.ForumChannelReader).Build();

            group.MapGet("/{guildId}", GetQuotesAsync).RequireAuthorization(readerPolicy);
        }

        private static async Task<Results<Ok<List<ForumChannel>>, NotFound, ForbidHttpResult>> GetQuotesAsync(ulong guildId, ClaimsPrincipal user, IQuoteRepository repository, IDiscordFacade discord, CancellationToken cancellationToken)
        {
            if (!user.IsAuthorizedForGuild(guildId))
                return TypedResults.Forbid();

            var client = discord.Client;
            var guild = client.GetGuild(guildId);
            if (guild == null)
                return TypedResults.NotFound();

            var forumChannels = guild.ForumChannels;
            var result = new List<ForumChannel>(forumChannels.Count);

            foreach (var forumChannel in forumChannels)
            {
                var active = await forumChannel.GetActiveThreadsAsync();
                var archived = await forumChannel.GetPublicArchivedThreadsAsync();

                var threads = new List<ForumThread>(active.Count + archived.Count);
                foreach (var thread in active)
                    threads.Add(new ForumThread(thread.Id, thread.Name, thread.CreatedAt, thread.IsArchived));
                foreach (var thread in archived)
                    threads.Add(new ForumThread(thread.Id, thread.Name, thread.CreatedAt, thread.IsArchived));

                result.Add(new ForumChannel(forumChannel.Id, forumChannel.Name, forumChannel.CreatedAt, threads));
            }

            return TypedResults.Ok(result);
        }
    }
}
