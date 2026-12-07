using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The status of the domain controller.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDomainController>))]
public sealed class StatusDomainController : OpenStringEnum<StatusDomainController>
{
    private StatusDomainController(string value) : base(value)
    {
    }

    public static readonly StatusDomainController Creating = new("Creating");

    public static readonly StatusDomainController Active = new("Active");

    public static readonly StatusDomainController Impaired = new("Impaired");

    public static readonly StatusDomainController Restoring = new("Restoring");

    public static readonly StatusDomainController Deleting = new("Deleting");

    public static readonly StatusDomainController Deleted = new("Deleted");

    public static readonly StatusDomainController Failed = new("Failed");

    public static readonly StatusDomainController Updating = new("Updating");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onImpaired,
        Func<TResult> onRestoring,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Impaired => onImpaired(),
            _ when this == Restoring => onRestoring(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onImpaired,
        Action onRestoring,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Impaired) onImpaired();
        else if (this == Restoring) onRestoring();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
