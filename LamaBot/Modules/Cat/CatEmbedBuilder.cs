using Discord;

namespace LamaBot.Modules.Cat
{
    public class CatEmbedBuilder : EmbedBuilder
    {
        public CatEmbedBuilder WithCat(string catUrl)
        {
            WithImageUrl(catUrl);
            return this;
        }
    }
}
