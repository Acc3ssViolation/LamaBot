using LamaBot.Modules.Cron;
using LamaBot.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LamaBot.Modules.Quotes
{
    internal static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddQuotes(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<IQuoteRepository, QuoteRepository>()
                .AddSingleton<QuoteReactionHook>()
                .AddSingleton<ICronActionProvider, QuoteOfTheDayActionProvider>()
                .AddSingleton<IHostedService>(sp => sp.GetRequiredService<QuoteReactionHook>())
                .AddSingleton<IReactionHook>(sp => sp.GetRequiredService<QuoteReactionHook>())
                .AddRouteMapper<QuoteRouteMapper>();
        }
    }
}
