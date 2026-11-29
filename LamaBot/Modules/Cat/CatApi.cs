using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace LamaBot.Modules.Cat
{
    internal class CatApi : ICatApi
    {
        private record CatRecord(
            [property:JsonPropertyName("id")]
            string Id,
            [property:JsonPropertyName("tags")]
            string[] Tags,
            [property:JsonPropertyName("created_at")]
            DateTimeOffset CreatedAt,
            [property:JsonPropertyName("url")]
            string Url,
            [property:JsonPropertyName("mimetype")]
            string MimeType);

        private static readonly Uri BaseUri = new("https://cataas.com/");

        private readonly HttpClient _httpClient;

        public CatApi(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<string> GetCatPictureAsync(CancellationToken cancellationToken)
        {
            var uri = new Uri(BaseUri, "cat?json=true");
            var response = await _httpClient.GetFromJsonAsync<CatRecord>(uri, cancellationToken).ConfigureAwait(false);
            if (response == null)
                throw new HttpRequestException("Unable to get CAT image");
            return response.Url;
        }
    }
}
