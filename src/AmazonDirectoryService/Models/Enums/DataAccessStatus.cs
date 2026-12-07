using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The current status of data access through the Directory Service Data API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataAccessStatus>))]
public sealed class DataAccessStatus : OpenStringEnum<DataAccessStatus>
{
    private DataAccessStatus(string value) : base(value)
    {
    }

    public static readonly DataAccessStatus Disabled = new("Disabled");

    public static readonly DataAccessStatus Disabling = new("Disabling");

    public static readonly DataAccessStatus Enabled = new("Enabled");

    public static readonly DataAccessStatus Enabling = new("Enabling");

    public static readonly DataAccessStatus Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onDisabling,
        Func<TResult> onEnabled,
        Func<TResult> onEnabling,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Enabling => onEnabling(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled,
        Action onDisabling,
        Action onEnabled,
        Action onEnabling,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Disabling) onDisabling();
        else if (this == Enabled) onEnabled();
        else if (this == Enabling) onEnabling();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
