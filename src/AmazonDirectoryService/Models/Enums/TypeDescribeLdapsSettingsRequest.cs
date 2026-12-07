using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The type of LDAP security to enable. Currently only the value Client is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDescribeLdapsSettingsRequest>))]
public sealed class TypeDescribeLdapsSettingsRequest : OpenStringEnum<TypeDescribeLdapsSettingsRequest>
{
    private TypeDescribeLdapsSettingsRequest(string value) : base(value)
    {
    }

    public static readonly TypeDescribeLdapsSettingsRequest Client = new("Client");

    public TResult Match<TResult>(Func<TResult> onClient, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Client => onClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onClient, Action<string> otherwise)
    {
        if (this == Client) onClient();
        else otherwise(Value);
    }
}
