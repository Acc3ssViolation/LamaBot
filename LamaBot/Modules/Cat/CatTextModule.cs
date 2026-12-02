using Discord.Commands;
using LamaBot.Modules.Quotes;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Cat
{
    public class CatTextModule : ModuleBase<SocketCommandContext>
    {
        private readonly ICatApi _catApi;

        public CatTextModule(ICatApi catApi)
        {
            _catApi = catApi ?? throw new ArgumentNullException(nameof(catApi));
        }

        [RequireContext(ContextType.Guild)]
        [Command("cat")]
        [Summary("Gets a cat.")]
        public async Task GetQuoteAsync()
        {
            var catUrl = await _catApi.GetCatPictureAsync(null, CancellationToken.None);

            await ReplyAsync(embed: new CatEmbedBuilder().WithCat(catUrl).Build());
        }
    }
}
