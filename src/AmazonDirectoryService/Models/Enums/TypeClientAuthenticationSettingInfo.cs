using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of client authentication for the specified directory. If no type is specified, a list of all client authentication types that are supported for the directory is retrieved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeClientAuthenticationSettingInfo>))]
public sealed class TypeClientAuthenticationSettingInfo : OpenStringEnum<TypeClientAuthenticationSettingInfo>
{
    private TypeClientAuthenticationSettingInfo(string value) : base(value)
    {
    }

    public static readonly TypeClientAuthenticationSettingInfo SmartCard = new("SmartCard");

    public static readonly TypeClientAuthenticationSettingInfo SmartCardOrPassword = new("SmartCardOrPassword");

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
