using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The status of the IP address block.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpRouteStatusMsg>))]
public sealed class IpRouteStatusMsg : OpenStringEnum<IpRouteStatusMsg>
{
    private IpRouteStatusMsg(string value) : base(value)
    {
    }

    public static readonly IpRouteStatusMsg Adding = new("Adding");

    public static readonly IpRouteStatusMsg Added = new("Added");

    public static readonly IpRouteStatusMsg Removing = new("Removing");

    public static readonly IpRouteStatusMsg Removed = new("Removed");

    public static readonly IpRouteStatusMsg AddFailed = new("AddFailed");

    public static readonly IpRouteStatusMsg RemoveFailed = new("RemoveFailed");

    public TResult Match<TResult>(Func<TResult> onAdding,
        Func<TResult> onAdded,
        Func<TResult> onRemoving,
        Func<TResult> onRemoved,
        Func<TResult> onAddFailed,
        Func<TResult> onRemoveFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Adding => onAdding(),
            _ when this == Added => onAdded(),
            _ when this == Removing => onRemoving(),
            _ when this == Removed => onRemoved(),
            _ when this == AddFailed => onAddFailed(),
            _ when this == RemoveFailed => onRemoveFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdding,
        Action onAdded,
        Action onRemoving,
        Action onRemoved,
        Action onAddFailed,
        Action onRemoveFailed,
        Action<string> otherwise)
    {
        if (this == Adding) onAdding();
        else if (this == Added) onAdded();
        else if (this == Removing) onRemoving();
        else if (this == Removed) onRemoved();
        else if (this == AddFailed) onAddFailed();
        else if (this == RemoveFailed) onRemoveFailed();
        else otherwise(Value);
    }
}
