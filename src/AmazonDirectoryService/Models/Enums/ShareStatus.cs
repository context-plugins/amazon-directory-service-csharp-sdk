using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Current directory status of the shared Managed Microsoft AD directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShareStatus>))]
public sealed class ShareStatus : OpenStringEnum<ShareStatus>
{
    private ShareStatus(string value) : base(value)
    {
    }

    public static readonly ShareStatus Shared = new("Shared");

    public static readonly ShareStatus PendingAcceptance = new("PendingAcceptance");

    public static readonly ShareStatus Rejected = new("Rejected");

    public static readonly ShareStatus Rejecting = new("Rejecting");

    public static readonly ShareStatus RejectFailed = new("RejectFailed");

    public static readonly ShareStatus Sharing = new("Sharing");

    public static readonly ShareStatus ShareFailed = new("ShareFailed");

    public static readonly ShareStatus Deleted = new("Deleted");

    public static readonly ShareStatus Deleting = new("Deleting");

    public TResult Match<TResult>(Func<TResult> onShared,
        Func<TResult> onPendingAcceptance,
        Func<TResult> onRejected,
        Func<TResult> onRejecting,
        Func<TResult> onRejectFailed,
        Func<TResult> onSharing,
        Func<TResult> onShareFailed,
        Func<TResult> onDeleted,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shared => onShared(),
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Rejected => onRejected(),
            _ when this == Rejecting => onRejecting(),
            _ when this == RejectFailed => onRejectFailed(),
            _ when this == Sharing => onSharing(),
            _ when this == ShareFailed => onShareFailed(),
            _ when this == Deleted => onDeleted(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onShared,
        Action onPendingAcceptance,
        Action onRejected,
        Action onRejecting,
        Action onRejectFailed,
        Action onSharing,
        Action onShareFailed,
        Action onDeleted,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Shared) onShared();
        else if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Rejected) onRejected();
        else if (this == Rejecting) onRejecting();
        else if (this == RejectFailed) onRejectFailed();
        else if (this == Sharing) onSharing();
        else if (this == ShareFailed) onShareFailed();
        else if (this == Deleted) onDeleted();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
