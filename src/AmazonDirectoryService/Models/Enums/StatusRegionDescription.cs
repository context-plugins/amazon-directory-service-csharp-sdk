using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The status of the replication process for the specified Region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRegionDescription>))]
public sealed class StatusRegionDescription : OpenStringEnum<StatusRegionDescription>
{
    private StatusRegionDescription(string value) : base(value)
    {
    }

    public static readonly StatusRegionDescription Requested = new("Requested");

    public static readonly StatusRegionDescription Creating = new("Creating");

    public static readonly StatusRegionDescription Created = new("Created");

    public static readonly StatusRegionDescription Active = new("Active");

    public static readonly StatusRegionDescription Inoperable = new("Inoperable");

    public static readonly StatusRegionDescription Impaired = new("Impaired");

    public static readonly StatusRegionDescription Restoring = new("Restoring");

    public static readonly StatusRegionDescription RestoreFailed = new("RestoreFailed");

    public static readonly StatusRegionDescription Deleting = new("Deleting");

    public static readonly StatusRegionDescription Deleted = new("Deleted");

    public static readonly StatusRegionDescription Failed = new("Failed");

    public static readonly StatusRegionDescription Updating = new("Updating");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onActive,
        Func<TResult> onInoperable,
        Func<TResult> onImpaired,
        Func<TResult> onRestoring,
        Func<TResult> onRestoreFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Active => onActive(),
            _ when this == Inoperable => onInoperable(),
            _ when this == Impaired => onImpaired(),
            _ when this == Restoring => onRestoring(),
            _ when this == RestoreFailed => onRestoreFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onCreating,
        Action onCreated,
        Action onActive,
        Action onInoperable,
        Action onImpaired,
        Action onRestoring,
        Action onRestoreFailed,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Active) onActive();
        else if (this == Inoperable) onInoperable();
        else if (this == Impaired) onImpaired();
        else if (this == Restoring) onRestoring();
        else if (this == RestoreFailed) onRestoreFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
