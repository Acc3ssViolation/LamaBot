using Discord;
using Discord.Interactions;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot
{
    public abstract class CachedAutocompleteHandler : AutocompleteHandler
    {
        private readonly IMemoryCache _cache;

        public CachedAutocompleteHandler(IMemoryCache cache)
        {
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public override async Task<AutocompletionResult> GenerateSuggestionsAsync(IInteractionContext context, IAutocompleteInteraction autocompleteInteraction, IParameterInfo parameter, IServiceProvider services)
        {
            IEnumerable<string> options = await GetCachedOptionsAsync(CancellationToken.None);
            options = options.Where(t => t.Length >= 1 && t.Length <= 100);

            var search = autocompleteInteraction.Data.Current.Value.ToString() ?? "";
            if (search.Length > 0)
                options = options.Where(t => t.Contains(search, StringComparison.OrdinalIgnoreCase));

            var suggestions = options
                .Take(25)
                .Select(t => new AutocompleteResult(t, t));

            return AutocompletionResult.FromSuccess(suggestions);
        }

        private async Task<List<string>> GetCachedOptionsAsync(CancellationToken cancellationToken)
        {
            return await _cache.GetOrCreateAsync($"{GetType().FullName}.options", async (entry) =>
            {
                var tags = await GetOptionsAsync(cancellationToken).ConfigureAwait(false);
                entry.AbsoluteExpirationRelativeToNow = CacheLifetime;
                return tags;
            }) ?? [];
        }

        protected abstract TimeSpan CacheLifetime { get; }

        protected abstract Task<List<string>> GetOptionsAsync(CancellationToken cancellationToken);
    }
}
