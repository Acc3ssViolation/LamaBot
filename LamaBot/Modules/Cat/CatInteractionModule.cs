using Discord;
using Discord.Interactions;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Cat
{
    [CommandContextType(InteractionContextType.Guild)]
    public class CatInteractionModule : InteractionModuleBase
    {
        private readonly ICatApi _catApi;

        public CatInteractionModule(ICatApi catApi)
        {
            _catApi = catApi ?? throw new ArgumentNullException(nameof(catApi));
        }

        [SlashCommand("cat", "Get a random cat")]
        public async Task GetCatAsync([Summary("tag"), Autocomplete(typeof(CatTagHandler))] string? tag = null)
        {
            await DeferAsync();

            try
            {
                var catUrl = await _catApi.GetCatPictureAsync(tag, CancellationToken.None);

                await ModifyOriginalResponseAsync(msg =>
                {
                    msg.Embed = new CatEmbedBuilder().WithCat(catUrl).Build();
                });
            }
            catch (HttpRequestException exc)
            {
                var message = "Something went cat-astrophically wrong";
                if (exc.StatusCode.HasValue && exc.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    message = "That cat-agory contains no cats :(";
                }

                await ModifyOriginalResponseAsync(msg =>
                {
                    msg.Content = message;
                });
            }
        }
    }

    public class CatTagHandler : AutocompleteHandler
    {
        private readonly ICatApi _catApi;
        private readonly IMemoryCache _cache;

        public CatTagHandler(ICatApi catApi, IMemoryCache cache)
        {
            _catApi = catApi ?? throw new ArgumentNullException(nameof(catApi));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public override async Task<AutocompletionResult> GenerateSuggestionsAsync(IInteractionContext context, IAutocompleteInteraction autocompleteInteraction, IParameterInfo parameter, IServiceProvider services)
        {
            IEnumerable<string> tags = await GetCachedTagsAsync(CancellationToken.None);
            tags = tags.Where(t => t.Length >= 1 && t.Length <= 100);

            var search = autocompleteInteraction.Data.Current.Value.ToString() ?? "";
            if (search.Length > 0)
                tags = tags.Where(t => t.Contains(search, StringComparison.OrdinalIgnoreCase));

            var suggestions = tags
                .Take(25)
                .Select(t => new AutocompleteResult(t, t));

            return AutocompletionResult.FromSuccess(suggestions);
        }

        private async Task<List<string>> GetCachedTagsAsync(CancellationToken cancellationToken)
        {
            return await _cache.GetOrCreateAsync("tags", async (entry) =>
            {
                var tags = await _catApi.GetTagsAsync(cancellationToken).ConfigureAwait(false);
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return tags;
            }) ?? [];
        }
    }
}
