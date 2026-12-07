using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of client authentication to disable. Currently the only parameter "SmartCard" is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDisableClientAuthenticationRequest>))]
public sealed class TypeDisableClientAuthenticationRequest : OpenStringEnum<TypeDisableClientAuthenticationRequest>
{
    private TypeDisableClientAuthenticationRequest(string value) : base(value)
    {
    }

    public static readonly TypeDisableClientAuthenticationRequest SmartCard = new("SmartCard");

    public static readonly TypeDisableClientAuthenticationRequest SmartCardOrPassword = new("SmartCardOrPassword");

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
