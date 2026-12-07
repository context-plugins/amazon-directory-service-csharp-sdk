using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of client authentication to enable. Currently only the value SmartCard is supported. Smart card authentication in AD Connector requires that you enable Kerberos Constrained Delegation for the Service User to the LDAP service in your self-managed AD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnableClientAuthenticationRequest>))]
public sealed class TypeEnableClientAuthenticationRequest : OpenStringEnum<TypeEnableClientAuthenticationRequest>
{
    private TypeEnableClientAuthenticationRequest(string value) : base(value)
    {
    }

    public static readonly TypeEnableClientAuthenticationRequest SmartCard = new("SmartCard");

    public static readonly TypeEnableClientAuthenticationRequest SmartCardOrPassword = new("SmartCardOrPassword");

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
