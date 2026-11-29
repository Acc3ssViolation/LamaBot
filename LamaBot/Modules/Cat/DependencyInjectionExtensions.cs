using Microsoft.Extensions.DependencyInjection;

namespace LamaBot.Modules.Cat
{
    internal static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddCat(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<ICatApi, CatApi>();
        }
    }
}
