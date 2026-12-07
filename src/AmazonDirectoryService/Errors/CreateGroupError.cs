using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDirectoryService.Core.ErrorResponse;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Errors;

public sealed class CreateGroupError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<DirectoryUnavailableException> _directoryUnavailableExceptionValue;

    private readonly Optional<DsDataAccessDeniedException> _dsDataAccessDeniedExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private CreateGroupError(Optional<ConflictException> conflictExceptionValue,
        Optional<DirectoryUnavailableException> directoryUnavailableExceptionValue,
        Optional<DsDataAccessDeniedException> dsDataAccessDeniedExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _directoryUnavailableExceptionValue = directoryUnavailableExceptionValue;
        _dsDataAccessDeniedExceptionValue = dsDataAccessDeniedExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static CreateGroupError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static CreateGroupError AsDirectoryUnavailableException(DirectoryUnavailableException value) =>
        new(default, Optional<DirectoryUnavailableException>.Some(value), default, default, default, default);

    private static CreateGroupError AsDsDataAccessDeniedException(DsDataAccessDeniedException value) =>
        new(default, default, Optional<DsDataAccessDeniedException>.Some(value), default, default, default);

    private static CreateGroupError AsInternalServerException(InternalServerException value) =>
        new(default, default, default, Optional<InternalServerException>.Some(value), default, default);

    private static CreateGroupError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static CreateGroupError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value) =>
        _directoryUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value) =>
        _dsDataAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<DirectoryUnavailableException, TResult> onDirectoryUnavailableException,
        Func<DsDataAccessDeniedException, TResult> onDsDataAccessDeniedException,
        Func<InternalServerException, TResult> onInternalServerException,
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
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateGroupError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<DirectoryUnavailableException> onDirectoryUnavailableException,
        Action<DsDataAccessDeniedException> onDsDataAccessDeniedException,
        Action<InternalServerException> onInternalServerException,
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
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateGroupError)} holds no value.");
    }

    private static Task<CreateGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<DirectoryUnavailableException>().As(AsDirectoryUnavailableException),
            403 => response.Json<DsDataAccessDeniedException>().As(AsDsDataAccessDeniedException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateGroupError> Response { get; } = new(Create);
}
