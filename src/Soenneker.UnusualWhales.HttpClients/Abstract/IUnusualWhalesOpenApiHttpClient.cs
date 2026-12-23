using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.UnusualWhales.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for UnusualWhales.
/// </summary>
public interface IUnusualWhalesOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached UnusualWhales client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
