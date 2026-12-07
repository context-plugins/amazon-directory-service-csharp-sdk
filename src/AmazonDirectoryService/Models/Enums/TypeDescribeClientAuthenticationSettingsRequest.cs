using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of client authentication for which to retrieve information. If no type is specified, a list of all client authentication types that are supported for the specified directory is retrieved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDescribeClientAuthenticationSettingsRequest>))]
public sealed class TypeDescribeClientAuthenticationSettingsRequest : OpenStringEnum<TypeDescribeClientAuthenticationSettingsRequest>
{
    private TypeDescribeClientAuthenticationSettingsRequest(string value) : base(value)
    {
    }

    public static readonly TypeDescribeClientAuthenticationSettingsRequest SmartCard = new("SmartCard");

    public static readonly TypeDescribeClientAuthenticationSettingsRequest SmartCardOrPassword = new(
        "SmartCardOrPassword");

    public TResult Match<TResult>(Func<TResult> onSmartCard,
        Func<TResult> onSmartCardOrPassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SmartCard => onSmartCard(),
            _ when this == SmartCardOrPassword => onSmartCardOrPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onSmartCard, Action onSmartCardOrPassword, Action<string> otherwise)
    {
        if (this == SmartCard) onSmartCard();
        else if (this == SmartCardOrPassword) onSmartCardOrPassword();
        else otherwise(Value);
    }
}
