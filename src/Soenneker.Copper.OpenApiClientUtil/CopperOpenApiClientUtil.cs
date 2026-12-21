using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Copper.HttpClients.Abstract;
using Soenneker.Copper.OpenApiClientUtil.Abstract;
using Soenneker.Copper.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Copper.OpenApiClientUtil;

/// <inheritdoc cref="ICopperOpenApiClientUtil"/>
public sealed class CopperOpenApiClientUtil : ICopperOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<CopperOpenApiClient> _client;

    public CopperOpenApiClientUtil(ICopperOpenApiHttpClient httpClientUtil, IConfiguration configuration)
    {
        _client = new AsyncSingleton<CopperOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (ICopperOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new CopperOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<CopperOpenApiClient> Get(CancellationToken cancellationToken = default)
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
