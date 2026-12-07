using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The state of the LDAPS settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LdapsStatus>))]
public sealed class LdapsStatus : OpenStringEnum<LdapsStatus>
{
    private LdapsStatus(string value) : base(value)
    {
    }

    public static readonly LdapsStatus Enabling = new("Enabling");

    public static readonly LdapsStatus Enabled = new("Enabled");

    public static readonly LdapsStatus EnableFailed = new("EnableFailed");

    public static readonly LdapsStatus Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onEnableFailed,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == EnableFailed => onEnableFailed(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onEnableFailed,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == EnableFailed) onEnableFailed();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
