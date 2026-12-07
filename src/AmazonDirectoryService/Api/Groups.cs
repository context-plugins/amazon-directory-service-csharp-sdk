using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonDirectoryService.Core;
using AmazonDirectoryService.Core.Exceptions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Core.Request;
using AmazonDirectoryService.Core.Response;
using AmazonDirectoryService.Errors;
using AmazonDirectoryService.Models;
using AmazonDirectoryService.Requests.Groups;

namespace AmazonDirectoryService.Api;

public sealed class Groups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Groups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGroupResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new group.
    /// </remarks>
    public Task<CreateGroupResult> CreateGroup(CreateGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsDirectoryServiceGroupmembershipsApi("/Groups/CreateGroup"),
            [],
            [new Param("DirectoryId", request.DirectoryId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGroupResult>(),
            CreateGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a group.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteGroup(DeleteGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsDirectoryServiceGroupmembershipsApi("/Groups/DeleteGroup"),
            [],
            [new Param("DirectoryId", request.DirectoryId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeGroupResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a specific group.
    /// </remarks>
    public Task<DescribeGroupResult> DescribeGroup(DescribeGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsDirectoryServiceGroupmembershipsApi("/Groups/DescribeGroup"),
            [],
            [new Param("DirectoryId", request.DirectoryId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeGroupResult>(),
            DescribeGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGroupsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns group information for the specified directory. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the ListGroups.NextToken member contains a token that you pass in the next call to ListGroups. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.
    /// </remarks>
    public Task<ListGroupsResult> ListGroups(ListGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsDirectoryServiceGroupmembershipsApi("/Groups/ListGroups"),
            [],
            [new Param("DirectoryId", request.DirectoryId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListGroupsResult>(),
            ListGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchGroupsResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches the specified directory for a group. You can find groups that match the SearchString parameter with the value of their attributes included in the SearchString parameter. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the SearchGroups.NextToken member contains a token that you pass in the next call to SearchGroups. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.
    /// </remarks>
    public Task<SearchGroupsResult> SearchGroups(SearchGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsDirectoryServiceGroupmembershipsApi("/Groups/SearchGroups"),
            [],
            [new Param("DirectoryId", request.DirectoryId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchGroupsResult>(),
            SearchGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates group information.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateGroup(UpdateGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsDirectoryServiceGroupmembershipsApi("/Groups/UpdateGroup"),
            [],
            [new Param("DirectoryId", request.DirectoryId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
