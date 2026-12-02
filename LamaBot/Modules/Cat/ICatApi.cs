using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Cat
{
    public interface ICatApi
    {
        Task<string> GetCatPictureAsync(string? tags, CancellationToken cancellationToken);

        Task<List<string>> GetTagsAsync(CancellationToken cancellationToken);
    }
}