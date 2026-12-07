using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDirectoryService.Core.ErrorResponse;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Errors;

public sealed class RemoveGroupMemberError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<DirectoryUnavailableException> _directoryUnavailableExceptionValue;

    private readonly Optional<DsDataAccessDeniedException> _dsDataAccessDeniedExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private RemoveGroupMemberError(Optional<ConflictException> conflictExceptionValue,
        Optional<DirectoryUnavailableException> directoryUnavailableExceptionValue,
        Optional<DsDataAccessDeniedException> dsDataAccessDeniedExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _directoryUnavailableExceptionValue = directoryUnavailableExceptionValue;
        _dsDataAccessDeniedExceptionValue = dsDataAccessDeniedExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static RemoveGroupMemberError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default, default);

    private static RemoveGroupMemberError AsDirectoryUnavailableException(DirectoryUnavailableException value) =>
        new(default, Optional<DirectoryUnavailableException>.Some(value), default, default, default, default, default);

    private static RemoveGroupMemberError AsDsDataAccessDeniedException(DsDataAccessDeniedException value) =>
        new(default, default, Optional<DsDataAccessDeniedException>.Some(value), default, default, default, default);

    private static RemoveGroupMemberError AsInternalServerException(InternalServerException value) =>
        new(default, default, default, Optional<InternalServerException>.Some(value), default, default, default);

    private static RemoveGroupMemberError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static RemoveGroupMemberError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static RemoveGroupMemberError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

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

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<DirectoryUnavailableException, TResult> onDirectoryUnavailableException,
        Func<DsDataAccessDeniedException, TResult> onDsDataAccessDeniedException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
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
            _ => throw new InvalidOperationException($"{nameof(RemoveGroupMemberError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<DirectoryUnavailableException> onDirectoryUnavailableException,
        Action<DsDataAccessDeniedException> onDsDataAccessDeniedException,
        Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetDirectoryUnavailableException(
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
        else throw new InvalidOperationException($"{nameof(RemoveGroupMemberError)} holds no value.");
    }

    private static Task<RemoveGroupMemberError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<DirectoryUnavailableException>().As(AsDirectoryUnavailableException),
            403 => response.Json<DsDataAccessDeniedException>().As(AsDsDataAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RemoveGroupMemberError> Response { get; } = new(Create);
}
