using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The current status of the update activity. Valid values include UPDATED, UPDATING, and UPDATE_FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDirectoryServiceOperationsApi>))]
public sealed class StatusAwsDirectoryServiceOperationsApi : OpenStringEnum<StatusAwsDirectoryServiceOperationsApi>
{
    private StatusAwsDirectoryServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDirectoryServiceOperationsApi Updated = new("Updated");

    public static readonly StatusAwsDirectoryServiceOperationsApi Updating = new("Updating");

    public static readonly StatusAwsDirectoryServiceOperationsApi UpdateFailed = new("UpdateFailed");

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
