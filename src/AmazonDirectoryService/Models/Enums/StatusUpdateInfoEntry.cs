using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The status of the update performed on the directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateInfoEntry>))]
public sealed class StatusUpdateInfoEntry : OpenStringEnum<StatusUpdateInfoEntry>
{
    private StatusUpdateInfoEntry(string value) : base(value)
    {
    }

    public static readonly StatusUpdateInfoEntry Updated = new("Updated");

    public static readonly StatusUpdateInfoEntry Updating = new("Updating");

    public static readonly StatusUpdateInfoEntry UpdateFailed = new("UpdateFailed");

    public TResult Match<TResult>(Func<TResult> onUpdated,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Updated => onUpdated(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdated, Action onUpdating, Action onUpdateFailed, Action<string> otherwise)
    {
        if (this == Updated) onUpdated();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
