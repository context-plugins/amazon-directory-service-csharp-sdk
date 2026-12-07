using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDirectoryService.Core.ErrorResponse;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Errors;

public sealed class ListGroupsForMemberError : ApiError
{
    private readonly Optional<DirectoryUnavailableException> _directoryUnavailableExceptionValue;

    private readonly Optional<DsDataAccessDeniedException> _dsDataAccessDeniedExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private ListGroupsForMemberError(Optional<DirectoryUnavailableException> directoryUnavailableExceptionValue,
        Optional<DsDataAccessDeniedException> dsDataAccessDeniedExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _directoryUnavailableExceptionValue = directoryUnavailableExceptionValue;
        _dsDataAccessDeniedExceptionValue = dsDataAccessDeniedExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static ListGroupsForMemberError AsDirectoryUnavailableException(DirectoryUnavailableException value) =>
        new(Optional<DirectoryUnavailableException>.Some(value), default, default, default, default, default);

    private static ListGroupsForMemberError AsDsDataAccessDeniedException(DsDataAccessDeniedException value) =>
        new(default, Optional<DsDataAccessDeniedException>.Some(value), default, default, default, default);

    private static ListGroupsForMemberError AsInternalServerException(InternalServerException value) =>
        new(default, default, Optional<InternalServerException>.Some(value), default, default, default);

    private static ListGroupsForMemberError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static ListGroupsForMemberError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static ListGroupsForMemberError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value) =>
        _directoryUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value) =>
        _dsDataAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DirectoryUnavailableException, TResult> onDirectoryUnavailableException,
        Func<DsDataAccessDeniedException, TResult> onDsDataAccessDeniedException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDirectoryUnavailableException(
                out var directoryUnavailableExceptionValue) => onDirectoryUnavailableException(
                directoryUnavailableExceptionValue),
            _ when TryGetDsDataAccessDeniedException(
                out var dsDataAccessDeniedExceptionValue) => onDsDataAccessDeniedException(
                dsDataAccessDeniedExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListGroupsForMemberError)} holds no value.")
        };

    public void Match(Action<DirectoryUnavailableException> onDirectoryUnavailableException,
        Action<DsDataAccessDeniedException> onDsDataAccessDeniedException,
        Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetDirectoryUnavailableException(
            out var directoryUnavailableExceptionValue)) onDirectoryUnavailableException(
            directoryUnavailableExceptionValue);
        else if (TryGetDsDataAccessDeniedException(
            out var dsDataAccessDeniedExceptionValue)) onDsDataAccessDeniedException(dsDataAccessDeniedExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListGroupsForMemberError)} holds no value.");
    }

    private static Task<ListGroupsForMemberError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<DirectoryUnavailableException>().As(AsDirectoryUnavailableException),
            403 => response.Json<DsDataAccessDeniedException>().As(AsDsDataAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListGroupsForMemberError> Response { get; } = new(Create);
}
