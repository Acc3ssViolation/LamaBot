using LamaBot.Database;
using LamaBot.Modules.Quotes;
using Microsoft.Extensions.DependencyInjection;

namespace LamaBot.Tests
{
    public class QuoteRepositoryTest
    {
        private const ulong GuildId_One = 666;
        private const ulong GuildId_Two = 555;

        [Fact]
        public async Task CanAddQuotes()
        {
            var repository = CreateRepository();

            var quote = new Quote(GuildId_One, 0, 420, "Test User 1", 69, "NSFW", "This is a test", 7821023, DateTime.UtcNow);
            var addedQuote = await repository.AddQuoteAsync(quote, TestContext.Current.CancellationToken);
            Assert.NotEqual(0, addedQuote.Id);

            quote = quote with { Id = addedQuote.Id };
            Assert.Equal(quote, addedQuote);

            var retreivedQuote = await repository.GetQuoteAsync(quote.GuildId, quote.Id, TestContext.Current.CancellationToken);
            Assert.Equal(quote, retreivedQuote);
        }

        [Fact]
        public async Task CanUpdateQuotes()
        {
            var repository = CreateRepository();

            var quote = new Quote(GuildId_One, 0, 420, "Test User 1", 69, "NSFW", "This is a test", 7821023, DateTime.UtcNow);
            var addedQuote = await repository.AddQuoteAsync(quote, TestContext.Current.CancellationToken);
            Assert.NotEqual(0, addedQuote.Id);
            quote = quote with { Id = addedQuote.Id };

            var updatedQuote = await repository.UpdateQuoteAsync(quote.GuildId, quote.MessageId, "This is an updated test", TestContext.Current.CancellationToken);
            Assert.NotNull(updatedQuote);
            Assert.NotEqual(addedQuote, updatedQuote);
            Assert.Equal("This is an updated test", updatedQuote.Content);

            var retreivedQuote = await repository.GetQuoteAsync(quote.GuildId, quote.Id, TestContext.Current.CancellationToken);
            Assert.Equal(updatedQuote, retreivedQuote);
        }

        [Fact]
        public async Task CanNotUpdateNonExistantQuotes()
        {
            var repository = CreateRepository();

            var updatedQuote = await repository.UpdateQuoteAsync(GuildId_One, 69, "This is an updated test", TestContext.Current.CancellationToken);
            Assert.Null(updatedQuote);
        }

        [Fact]
        public async Task CanDeleteQuotes()
        {
            var repository = CreateRepository();

            var quote = new Quote(GuildId_One, 0, 420, "Test User 1", 69, "NSFW", "This is a test", 7821023, DateTime.UtcNow);
            var addedQuote = await repository.AddQuoteAsync(quote, TestContext.Current.CancellationToken);
            Assert.NotEqual(0, addedQuote.Id);

            var deleted = await repository.DeleteQuoteAsync(GuildId_One, addedQuote.Id, TestContext.Current.CancellationToken);
            Assert.True(deleted);

            var retreivedQuote = await repository.GetQuoteAsync(quote.GuildId, quote.Id, TestContext.Current.CancellationToken);
            Assert.Null(retreivedQuote);

            deleted = await repository.DeleteQuoteAsync(GuildId_One, addedQuote.Id, TestContext.Current.CancellationToken);
            Assert.False(deleted);
        }

        [Fact]
        public async Task CanGetRandomQuotes()
        {
            var quotes = new List<Quote>
            {
                new Quote(GuildId_One, 0, 420, "Test User 1", 69, "NSFW", "This is a test", 12412023, DateTime.UtcNow),
                new Quote(GuildId_One, 0, 422, "Test User 2", 69, "ADS", "This is a test", 781223, DateTime.UtcNow),
                new Quote(GuildId_One, 0, 423, "Test User 3", 69, "KLO", "This is a test", 2121023, DateTime.UtcNow),
                new Quote(GuildId_One, 0, 420, "Test User 1", 69, "NMJA", "This is a test", 1121023, DateTime.UtcNow),
                new Quote(GuildId_One, 0, 422, "Test User 2", 69, "BZZA", "This is a test", 7821013, DateTime.UtcNow),


                new Quote(GuildId_Two, 0, 429, "Other Test User 1", 169, "NSFW", "This is a test", 12412023, DateTime.UtcNow),
                new Quote(GuildId_Two, 0, 427, "Other Test User 2", 169, "ADS", "This is a test", 781223, DateTime.UtcNow),
                new Quote(GuildId_Two, 0, 428, "Other Test User 3", 169, "KLO", "This is a test", 2121023, DateTime.UtcNow),
                new Quote(GuildId_Two, 0, 429, "Other Test User 1", 169, "NMJA", "This is a test", 1121023, DateTime.UtcNow),
                new Quote(GuildId_Two, 0, 427, "Other Test User 2", 169, "BZZA", "This is a test", 7821013, DateTime.UtcNow),
            };

            var repository = CreateRepository();

            for (var i = 0; i < quotes.Count; i++)
            {
                var quote = quotes[i];
                var addedQuote = await repository.AddQuoteAsync(quote, TestContext.Current.CancellationToken);
                quotes[i] = quote with { Id = addedQuote.Id };
            }
            
            for (var i = 0; i < 1000; i++)
            {
                var quote = await repository.GetRandomQuoteAsync(GuildId_One, cancellationToken: TestContext.Current.CancellationToken);
                Assert.NotNull(quote);

                Assert.Equal(GuildId_One, quote.GuildId);
                Assert.Contains(quote, quotes);
            }
        }

        [Fact]
        public async Task CanGetAllQuotes()
        {
            var quotes = new List<Quote>
            {
                new Quote(GuildId_One, 1, 422, "Test User 2", 69, "ADS", "This is a test", 781223, DateTime.UtcNow),
                new Quote(GuildId_One, 2, 423, "Test User 3", 69, "KLO", "This is a test", 2121023, DateTime.UtcNow),
                new Quote(GuildId_One, 3, 420, "Test User 1", 69, "NMJA", "This is a test", 1121023, DateTime.UtcNow),
                new Quote(GuildId_One, 4, 422, "Test User 2", 69, "BZZA", "This is a test", 7821013, DateTime.UtcNow),
                new Quote(GuildId_One, 9, 420, "Test User 1", 69, "NSFW", "This is a test", 12412023, DateTime.UtcNow),

                new Quote(GuildId_Two, 1, 429, "Other Test User 1", 169, "NSFW", "This is a test", 12412023, DateTime.UtcNow),
                new Quote(GuildId_Two, 2, 427, "Other Test User 2", 169, "ADS", "This is a test", 781223, DateTime.UtcNow),
                new Quote(GuildId_Two, 3, 428, "Other Test User 3", 169, "KLO", "This is a test", 2121023, DateTime.UtcNow),
                new Quote(GuildId_Two, 4, 429, "Other Test User 1", 169, "NMJA", "This is a test", 1121023, DateTime.UtcNow),
                new Quote(GuildId_Two, 5, 427, "Other Test User 2", 169, "BZZA", "This is a test", 7821013, DateTime.UtcNow),
            };

            var repository = CreateRepository();

            foreach (var quote in quotes)
                await repository.InsertQuoteAsync(quote, TestContext.Current.CancellationToken);

            var guildOneQuotes = await repository.GetQuotesAsync(GuildId_One, TestContext.Current.CancellationToken);

            Assert.Equal(quotes.Where(q => q.GuildId == GuildId_One), guildOneQuotes);
        }

        [Fact]
        public async Task CanNotGetRandomQuotesFromEmptyServers()
        {
            var repository = CreateRepository();

            var quote = await repository.GetRandomQuoteAsync(GuildId_One, cancellationToken: TestContext.Current.CancellationToken);
            Assert.Null(quote);
        }

        private static IQuoteRepository CreateRepository(Action<IServiceProvider>? action = null)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<ApplicationDbContextFactory>();
            services.AddSingleton<Func<ApplicationDbContext>>((sp) => () => sp.GetRequiredService<ApplicationDbContextFactory>().CreateContext());
            services.AddSingleton<QuoteRepository>();
            var sp = services.BuildServiceProvider();

            action?.Invoke(sp);

            var repository = sp.GetRequiredService<QuoteRepository>();
            return repository;
        }
    }
}
