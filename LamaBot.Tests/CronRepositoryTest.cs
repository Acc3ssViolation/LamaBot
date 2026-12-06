using Cronos;
using LamaBot.Database;
using LamaBot.Modules.Cron;
using Microsoft.Extensions.DependencyInjection;

namespace LamaBot.Tests
{
    public class CronRepositoryTest
    {
        private const ulong GuildId_One = 666;
        private const ulong GuildId_Two = 555;

        [Fact]
        public async Task CanAddMessages()
        {
            var repository = CreateRepository();
            var message = new CronMessage(GuildId_One, 64, "happy-bday-bitch", CronExpression.Parse("1 * * * *"), "Haha you fool!");

            var addedMessage = await repository.AddMessageAsync(message, TestContext.Current.CancellationToken);
            Assert.Equal(message, addedMessage);
            
            var retreivedMessages = await repository.GetMessagesAsync(message.GuildId, TestContext.Current.CancellationToken);
            Assert.Single(retreivedMessages, message);
        }

        [Fact]
        public async Task CanDeleteMessages()
        {
            var repository = CreateRepository();
            var message = new CronMessage(GuildId_One, 64, "happy-bday-bitch", CronExpression.Parse("1 * * * *"), "Haha you fool!");

            var addedMessage = await repository.AddMessageAsync(message, TestContext.Current.CancellationToken);
            Assert.Equal(message, addedMessage);

            var deleted = await repository.DeleteMessageAsync(GuildId_One, message.Id, TestContext.Current.CancellationToken);
            Assert.True(deleted);

            var retreivedMessages = await repository.GetMessagesAsync(message.GuildId, TestContext.Current.CancellationToken);
            Assert.Empty(retreivedMessages);

            deleted = await repository.DeleteMessageAsync(GuildId_One, message.Id, TestContext.Current.CancellationToken);
            Assert.False(deleted);
        }

        [Fact]
        public async Task CanGetMessagesForOneGuild()
        {
            var messages = new List<CronMessage>
            {
                new CronMessage(GuildId_One, 64, "happy-bday-bitch", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_One, 64, "wc-poepen", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_One, 64, "ghasdasd", CronExpression.Parse("1 * * * *"), "Magic!"),
                new CronMessage(GuildId_One, 64, "give-me-flowers", CronExpression.Parse("1 * 3 * *"), "<ago!"),
                new CronMessage(GuildId_One, 64, "hoi", CronExpression.Parse("* * * * *"), "Haha you fools!"),


                new CronMessage(GuildId_Two, 32, "happy-bday-bitch", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_Two, 32, "wc-poepen", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_Two, 32, "ghasdasd", CronExpression.Parse("1 * * * *"), "Magic!"),
                new CronMessage(GuildId_Two, 32, "give-me-flowers", CronExpression.Parse("1 * 3 * *"), "<ago!"),
                new CronMessage(GuildId_Two, 32, "hoi", CronExpression.Parse("* * * * *"), "Haha you fools!"),
            };

            var repository = CreateRepository();

            foreach (var message in messages)
                await repository.AddMessageAsync(message, TestContext.Current.CancellationToken);
            
            var guildOneMessages = await repository.GetMessagesAsync(GuildId_One, TestContext.Current.CancellationToken);
            Assert.Equal(messages.Where(m => m.GuildId == GuildId_One).OrderBy(m => m.Id), guildOneMessages);
        }

        [Fact]
        public async Task CanGetMessagesForAllGuilds()
        {
            var messages = new List<CronMessage>
            {
                new CronMessage(GuildId_One, 64, "happy-bday-bitch", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_One, 64, "wc-poepen", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_One, 64, "ghasdasd", CronExpression.Parse("1 * * * *"), "Magic!"),
                new CronMessage(GuildId_One, 64, "give-me-flowers", CronExpression.Parse("1 * 3 * *"), "<ago!"),
                new CronMessage(GuildId_One, 64, "hoi", CronExpression.Parse("* * * * *"), "Haha you fools!"),


                new CronMessage(GuildId_Two, 32, "happy-bday-bitch", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_Two, 32, "wc-poepen", CronExpression.Parse("1 * * * *"), "Haha you fool!"),
                new CronMessage(GuildId_Two, 32, "ghasdasd", CronExpression.Parse("1 * * * *"), "Magic!"),
                new CronMessage(GuildId_Two, 32, "give-me-flowers", CronExpression.Parse("1 * 3 * *"), "<ago!"),
                new CronMessage(GuildId_Two, 32, "hoi", CronExpression.Parse("* * * * *"), "Haha you fools!"),
            };

            var repository = CreateRepository();

            foreach (var message in messages)
                await repository.AddMessageAsync(message, TestContext.Current.CancellationToken);

            var allMessages = await repository.GetMessagesAsync(null, TestContext.Current.CancellationToken);
            Assert.Equal(messages, allMessages);
        }

        private static ICronRepository CreateRepository(Action<IServiceProvider>? action = null)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<ApplicationDbContextFactory>();
            services.AddSingleton<Func<ApplicationDbContext>>((sp) => () => sp.GetRequiredService<ApplicationDbContextFactory>().CreateContext());
            services.AddSingleton<CronRepository>();
            var sp = services.BuildServiceProvider();

            action?.Invoke(sp);

            var repository = sp.GetRequiredService<CronRepository>();
            return repository;
        }
    }
}
