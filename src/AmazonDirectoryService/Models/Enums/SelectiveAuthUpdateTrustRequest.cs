using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Updates selective authentication for the trust.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectiveAuthUpdateTrustRequest>))]
public sealed class SelectiveAuthUpdateTrustRequest : OpenStringEnum<SelectiveAuthUpdateTrustRequest>
{
    private SelectiveAuthUpdateTrustRequest(string value) : base(value)
    {
    }

    public static readonly SelectiveAuthUpdateTrustRequest Enabled = new("Enabled");

    public static readonly SelectiveAuthUpdateTrustRequest Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
