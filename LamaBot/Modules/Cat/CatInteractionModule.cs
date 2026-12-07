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
        public async Task GetCatAsync([Summary("tag", "A tag to specify what kind of cat you want!"), Autocomplete(typeof(CatTagHandler))] string? tag = null)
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

    public class CatTagHandler : CachedAutocompleteHandler
    {
        protected override TimeSpan CacheLifetime => TimeSpan.FromHours(1);

        private readonly ICatApi _catApi;

        public CatTagHandler(ICatApi catApi, IMemoryCache cache) : base(cache)
        {
            _catApi = catApi ?? throw new ArgumentNullException(nameof(catApi));
        }

        protected override async Task<List<string>> GetOptionsAsync(CancellationToken cancellationToken)
        {
            return await _catApi.GetTagsAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
