using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonDirectoryService.Core;
using AmazonDirectoryService.Core.Exceptions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Core.Request;
using AmazonDirectoryService.Core.Response;
using AmazonDirectoryService.Errors;
using AmazonDirectoryService.Requests.DirectoryDataAccess;

namespace AmazonDirectoryService.Api;

public sealed class DirectoryDataAccess
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DirectoryDataAccess(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Directory Data Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDirectoryDataAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Obtains status of directory data access enablement through the Directory Service Data API for the specified directory.
    /// </remarks>
    public Task DescribeDirectoryDataAccess(DescribeDirectoryDataAccessOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#DescribeDirectoryDataAccess"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeDirectoryDataAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Directory Data Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableDirectoryDataAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deactivates access to directory data via the Directory Service Data API for the specified directory. For more information, see Directory Service Data API Reference.
    /// </remarks>
    public Task DisableDirectoryDataAccess(DisableDirectoryDataAccessOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#DisableDirectoryDataAccess"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableDirectoryDataAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Directory Data Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableDirectoryDataAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables access to directory data via the Directory Service Data API for the specified directory. For more information, see Directory Service Data API Reference.
    /// </remarks>
    public Task EnableDirectoryDataAccess(EnableDirectoryDataAccessOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#EnableDirectoryDataAccess"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            EnableDirectoryDataAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
