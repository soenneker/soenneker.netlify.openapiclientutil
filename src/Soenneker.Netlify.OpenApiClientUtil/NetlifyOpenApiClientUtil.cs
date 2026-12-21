using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Netlify.HttpClients.Abstract;
using Soenneker.Netlify.OpenApiClientUtil.Abstract;
using Soenneker.Netlify.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Netlify.OpenApiClientUtil;

/// <inheritdoc cref="INetlifyOpenApiClientUtil" />
public sealed class NetlifyOpenApiClientUtil : INetlifyOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<NetlifyOpenApiClient> _client;

    public NetlifyOpenApiClientUtil(INetlifyOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<NetlifyOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (INetlifyOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new NetlifyOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<NetlifyOpenApiClient> Get(CancellationToken cancellationToken = default)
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
