using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The current stage of the directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Stage>))]
public sealed class Stage : OpenStringEnum<Stage>
{
    private Stage(string value) : base(value)
    {
    }

    public static readonly Stage Requested = new("Requested");

    public static readonly Stage Creating = new("Creating");

    public static readonly Stage Created = new("Created");

    public static readonly Stage Active = new("Active");

    public static readonly Stage Inoperable = new("Inoperable");

    public static readonly Stage Impaired = new("Impaired");

    public static readonly Stage Restoring = new("Restoring");

    public static readonly Stage RestoreFailed = new("RestoreFailed");

    public static readonly Stage Deleting = new("Deleting");

    public static readonly Stage Deleted = new("Deleted");

    public static readonly Stage Failed = new("Failed");

    public static readonly Stage Updating = new("Updating");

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
