using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Fred.HttpClients.Abstract;
using Soenneker.Fred.OpenApiClientUtil.Abstract;
using Soenneker.Fred.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Fred.OpenApiClientUtil;

public sealed class FredOpenApiClientUtil : IFredOpenApiClientUtil
{
    private readonly AsyncSingleton<FredOpenApiClient> _client;

    public FredOpenApiClientUtil(IFredOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<FredOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new FredOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<FredOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}


