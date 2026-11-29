using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Cat
{
    public interface ICatApi
    {
        Task<string> GetCatPictureAsync(CancellationToken cancellationToken);
    }
}