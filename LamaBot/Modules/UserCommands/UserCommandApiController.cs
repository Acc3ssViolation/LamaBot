using LamaBot.Modules.Audit;
using LamaBot.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.UserCommands
{
    public class UserCommandRouteMapper : IRouteMapper
    {
        public void Map(WebApplication app)
        {
            var group = app.MapGroup("api/v1/usercommands");

            var readerPolicy = new AuthorizationPolicyBuilder().RequireRole(WebRoles.UserCommandReader).Build();
            var editorPolicy = new AuthorizationPolicyBuilder().RequireRole(WebRoles.UserCommandEditor).Build();

            group.MapGet("/{guildId}",
                async Task<Results<Ok<List<UserCommand>>, ForbidHttpResult>> (ClaimsPrincipal user, IUserCommandRepository repository, CancellationToken cancellationToken, ulong guildId) => 
                {
                    if (!user.IsAuthorizedForGuild(guildId))
                        return TypedResults.Forbid();

                    var userCommands = await repository.GetUserCommandsAsync(guildId, cancellationToken);
                    return TypedResults.Ok(userCommands);
                })
                .RequireAuthorization(readerPolicy);

            group.MapPost("/{guildId}",
                async Task<Results<Ok<UserCommand>, ForbidHttpResult>> (ClaimsPrincipal user, IUserCommandRepository repository, IAuditLog audit, CancellationToken cancellationToken, ulong guildId, UserCommand command) =>
                {
                    if (!user.IsAuthorizedForGuild(guildId))
                        return TypedResults.Forbid();

                    command = command with { GuildId = guildId, Id = 0 };
                    command = await repository.AddCommandAsync(command, cancellationToken);
                    await audit.LogAsync(guildId, 0, nameof(LamaBot.Modules.UserCommands), $"Command {command.Id} added via Web API");
                    return TypedResults.Ok(command);
                })
                .RequireAuthorization(editorPolicy);

            group.MapPut("/{guildId}/{commandId}",
                async Task<Results<Ok<UserCommand>, ForbidHttpResult>> (ClaimsPrincipal user, IUserCommandRepository repository, IAuditLog audit, CancellationToken cancellationToken, ulong guildId, ulong commandId, UserCommand command) =>
                {
                    if (!user.IsAuthorizedForGuild(guildId))
                        return TypedResults.Forbid();

                    command = command with { GuildId = guildId, Id = commandId };
                    command = await repository.UpdateCommandAsync(command, cancellationToken);
                    await audit.LogAsync(guildId, 0, nameof(LamaBot.Modules.UserCommands), $"Command {command.Id} updated via Web API");
                    return TypedResults.Ok(command);
                })
                .RequireAuthorization(editorPolicy);

            group.MapDelete("/{guildId}/{commandId}",
                async Task<Results<NoContent, ForbidHttpResult>> (ClaimsPrincipal user, IUserCommandRepository repository, IAuditLog audit, CancellationToken cancellationToken, ulong guildId, ulong commandId) =>
                {
                    if (!user.IsAuthorizedForGuild(guildId))
                        return TypedResults.Forbid();

                    await repository.DeleteCommandAsync(guildId, commandId, cancellationToken);
                    await audit.LogAsync(guildId, 0, nameof(LamaBot.Modules.UserCommands), $"Command {commandId} deleted via Web API");
                    return TypedResults.NoContent();
                })
                .RequireAuthorization(editorPolicy);
        }
    }
}
