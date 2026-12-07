using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RequestDetailedStatus>))]
public sealed class RequestDetailedStatus : OpenStringEnum<RequestDetailedStatus>
{
    private RequestDetailedStatus(string value) : base(value)
    {
    }

    public static readonly RequestDetailedStatus Requested = new("Requested");

    public static readonly RequestDetailedStatus Updating = new("Updating");

    public static readonly RequestDetailedStatus Updated = new("Updated");

    public static readonly RequestDetailedStatus Failed = new("Failed");

    public static readonly RequestDetailedStatus Default = new("Default");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onUpdating,
        Func<TResult> onUpdated,
        Func<TResult> onFailed,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Updating => onUpdating(),
            _ when this == Updated => onUpdated(),
            _ when this == Failed => onFailed(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onUpdating,
        Action onUpdated,
        Action onFailed,
        Action onDefault,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Updating) onUpdating();
        else if (this == Updated) onUpdated();
        else if (this == Failed) onFailed();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
