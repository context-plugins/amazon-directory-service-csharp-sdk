using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The overall status of the request to update the directory setting request. If the directory setting is deployed in more than one region, and the request fails in any region, the overall status is Failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequestStatus>))]
public sealed class RequestStatus : OpenStringEnum<RequestStatus>
{
    private RequestStatus(string value) : base(value)
    {
    }

    public static readonly RequestStatus Requested = new("Requested");

    public static readonly RequestStatus Updating = new("Updating");

    public static readonly RequestStatus Updated = new("Updated");

    public static readonly RequestStatus Failed = new("Failed");

    public static readonly RequestStatus Default = new("Default");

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
