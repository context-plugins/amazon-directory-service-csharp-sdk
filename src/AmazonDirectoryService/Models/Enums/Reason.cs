using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Reason the request failed for the specified directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason InvalidDirectoryState = new("INVALID_DIRECTORY_STATE");

    public static readonly Reason DirectoryTimeout = new("DIRECTORY_TIMEOUT");

    public static readonly Reason DirectoryResourcesExceeded = new("DIRECTORY_RESOURCES_EXCEEDED");

    public static readonly Reason NoDiskSpace = new("NO_DISK_SPACE");

    public static readonly Reason TrustAuthFailure = new("TRUST_AUTH_FAILURE");

    public TResult Match<TResult>(Func<TResult> onInvalidDirectoryState,
        Func<TResult> onDirectoryTimeout,
        Func<TResult> onDirectoryResourcesExceeded,
        Func<TResult> onNoDiskSpace,
        Func<TResult> onTrustAuthFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidDirectoryState => onInvalidDirectoryState(),
            _ when this == DirectoryTimeout => onDirectoryTimeout(),
            _ when this == DirectoryResourcesExceeded => onDirectoryResourcesExceeded(),
            _ when this == NoDiskSpace => onNoDiskSpace(),
            _ when this == TrustAuthFailure => onTrustAuthFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidDirectoryState,
        Action onDirectoryTimeout,
        Action onDirectoryResourcesExceeded,
        Action onNoDiskSpace,
        Action onTrustAuthFailure,
        Action<string> otherwise)
    {
        if (this == InvalidDirectoryState) onInvalidDirectoryState();
        else if (this == DirectoryTimeout) onDirectoryTimeout();
        else if (this == DirectoryResourcesExceeded) onDirectoryResourcesExceeded();
        else if (this == NoDiskSpace) onNoDiskSpace();
        else if (this == TrustAuthFailure) onTrustAuthFailure();
        else otherwise(Value);
    }
}
