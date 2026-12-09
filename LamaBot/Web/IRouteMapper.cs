using LamaBot.Modules.UserCommands;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace LamaBot.Web
{
    internal interface IRouteMapper
    {
        void Map(WebApplication app);
    }

    internal static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddRouteMapper<T>(this IServiceCollection serviceCollection) where T : class, IRouteMapper
        {
            return serviceCollection.AddSingleton<IRouteMapper, T>();
        }
    }
}
