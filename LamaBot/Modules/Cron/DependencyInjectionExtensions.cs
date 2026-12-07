using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LamaBot.Modules.Cron
{
    internal static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddCronMessages(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<ICronRepository, CronRepository>()
                .AddSingleton<ICronActionProvider, CronMessageActionProvider>()
                .AddSingleton<CronService>()
                .AddSingleton<IHostedService>(sp => sp.GetRequiredService<CronService>())
                .AddSingleton<ICronService>(sp => sp.GetRequiredService<CronService>())
                ;
        }
    }
}
