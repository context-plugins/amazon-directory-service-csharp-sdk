using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The function that the registered certificate performs. Valid values include ClientLDAPS or ClientCertAuth. The default value is ClientLDAPS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum ClientCertAuth = new("ClientCertAuth");

    public static readonly TypeEnum ClientLdaps = new("ClientLDAPS");

    public TResult Match<TResult>(Func<TResult> onClientCertAuth,
        Func<TResult> onClientLdaps,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClientCertAuth => onClientCertAuth(),
            _ when this == ClientLdaps => onClientLdaps(),
            _ => otherwise(Value)
        };

    public void Match(Action onClientCertAuth, Action onClientLdaps, Action<string> otherwise)
    {
        if (this == ClientCertAuth) onClientCertAuth();
        else if (this == ClientLdaps) onClientLdaps();
        else otherwise(Value);
    }
}
