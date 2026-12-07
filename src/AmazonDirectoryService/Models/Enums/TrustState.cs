using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The trust relationship state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustState>))]
public sealed class TrustState : OpenStringEnum<TrustState>
{
    private TrustState(string value) : base(value)
    {
    }

    public static readonly TrustState Creating = new("Creating");

    public static readonly TrustState Created = new("Created");

    public static readonly TrustState Verifying = new("Verifying");

    public static readonly TrustState VerifyFailed = new("VerifyFailed");

    public static readonly TrustState Verified = new("Verified");

    public static readonly TrustState Updating = new("Updating");

    public static readonly TrustState UpdateFailed = new("UpdateFailed");

    public static readonly TrustState Updated = new("Updated");

    public static readonly TrustState Deleting = new("Deleting");

    public static readonly TrustState Deleted = new("Deleted");

    public static readonly TrustState Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onVerifying,
        Func<TResult> onVerifyFailed,
        Func<TResult> onVerified,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onUpdated,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Verifying => onVerifying(),
            _ when this == VerifyFailed => onVerifyFailed(),
            _ when this == Verified => onVerified(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Updated => onUpdated(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreated,
        Action onVerifying,
        Action onVerifyFailed,
        Action onVerified,
        Action onUpdating,
        Action onUpdateFailed,
        Action onUpdated,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Verifying) onVerifying();
        else if (this == VerifyFailed) onVerifyFailed();
        else if (this == Verified) onVerified();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Updated) onUpdated();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
