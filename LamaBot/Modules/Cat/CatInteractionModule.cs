using Discord;
using Discord.Interactions;
using System;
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
        public async Task GetCatAsync()
        {
            await DeferAsync();

            var catUrl = await _catApi.GetCatPictureAsync(CancellationToken.None);

            await ModifyOriginalResponseAsync(msg =>
            {
                msg.Embed = new CatEmbedBuilder().WithCat(catUrl).Build();
            });
        }
    }
}
