using Soenneker.Fred.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Fred.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IFredOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached FRED client for both API versions.</summary>
    ValueTask<FredOpenApiClient> Get(CancellationToken cancellationToken = default);
}

