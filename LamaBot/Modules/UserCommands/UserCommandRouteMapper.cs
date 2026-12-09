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
            var group = app.MapGroup("api/v1/usercommands").WithTags("User Commands");

            var readerPolicy = new AuthorizationPolicyBuilder().RequireRole(WebRoles.UserCommandReader).Build();
            var editorPolicy = new AuthorizationPolicyBuilder().RequireRole(WebRoles.UserCommandEditor).Build();

            group.MapGet("/{guildId}", GetCommandsAsync).RequireAuthorization(readerPolicy);

            group.MapPost("/{guildId}", AddCommandAsync).RequireAuthorization(editorPolicy);
            group.MapPut("/{guildId}/{commandId}", UpdateCommandAsync).RequireAuthorization(editorPolicy);
            group.MapDelete("/{guildId}/{commandId}", DeleteCommandAsync).RequireAuthorization(editorPolicy);
        }

        private static async Task<Results<Ok<List<UserCommand>>, ForbidHttpResult>> GetCommandsAsync(ulong guildId, ClaimsPrincipal user, IUserCommandRepository repository, CancellationToken cancellationToken)
        {
            if (!user.IsAuthorizedForGuild(guildId))
                return TypedResults.Forbid();

            var userCommands = await repository.GetUserCommandsAsync(guildId, cancellationToken);
            return TypedResults.Ok(userCommands);
        }

        private static async Task<Results<Ok<UserCommand>, ForbidHttpResult>> AddCommandAsync(ulong guildId, UserCommand command, ClaimsPrincipal user, IUserCommandRepository repository, IAuditLog audit, CancellationToken cancellationToken)
        {
            if (!user.IsAuthorizedForGuild(guildId))
                return TypedResults.Forbid();

            command = command with { GuildId = guildId, Id = 0 };
            command = await repository.AddCommandAsync(command, cancellationToken);
            await audit.LogAsync(guildId, 0, nameof(LamaBot.Modules.UserCommands), $"Command {command.Id} added via Web API");
            return TypedResults.Ok(command);
        }

        private static async Task<Results<Ok<UserCommand>, ForbidHttpResult>> UpdateCommandAsync(ulong guildId, ulong commandId, UserCommand command, ClaimsPrincipal user, IUserCommandRepository repository, IAuditLog audit, CancellationToken cancellationToken)
        {
            if (!user.IsAuthorizedForGuild(guildId))
                return TypedResults.Forbid();

            command = command with { GuildId = guildId, Id = commandId };
            command = await repository.UpdateCommandAsync(command, cancellationToken);
            await audit.LogAsync(guildId, 0, nameof(LamaBot.Modules.UserCommands), $"Command {command.Id} updated via Web API");
            return TypedResults.Ok(command);
        }

        private static async Task<Results<NoContent, ForbidHttpResult>> DeleteCommandAsync(ulong guildId, ulong commandId, ClaimsPrincipal user, IUserCommandRepository repository, IAuditLog audit, CancellationToken cancellationToken)
        {
            if (!user.IsAuthorizedForGuild(guildId))
                return TypedResults.Forbid();

            await repository.DeleteCommandAsync(guildId, commandId, cancellationToken);
            await audit.LogAsync(guildId, 0, nameof(LamaBot.Modules.UserCommands), $"Command {commandId} deleted via Web API");
            return TypedResults.NoContent();
        }
    }
}
