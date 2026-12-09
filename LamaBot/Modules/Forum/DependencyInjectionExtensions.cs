using LamaBot.Modules.Cron;
using LamaBot.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LamaBot.Modules.Forum
{
    internal static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddForum(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddRouteMapper<ForumRouteMapper>()
                ;
        }
    }
}
