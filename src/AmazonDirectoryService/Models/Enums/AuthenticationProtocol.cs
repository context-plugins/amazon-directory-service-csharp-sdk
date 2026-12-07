using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The protocol specified for your RADIUS endpoints.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationProtocol>))]
public sealed class AuthenticationProtocol : OpenStringEnum<AuthenticationProtocol>
{
    private AuthenticationProtocol(string value) : base(value)
    {
    }

    public static readonly AuthenticationProtocol Pap = new("PAP");

    public static readonly AuthenticationProtocol Chap = new("CHAP");

    public static readonly AuthenticationProtocol MsChaPv1 = new("MS-CHAPv1");

    public static readonly AuthenticationProtocol MsChaPv2 = new("MS-CHAPv2");

    public TResult Match<TResult>(Func<TResult> onPap,
        Func<TResult> onChap,
        Func<TResult> onMsChaPv1,
        Func<TResult> onMsChaPv2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pap => onPap(),
            _ when this == Chap => onChap(),
            _ when this == MsChaPv1 => onMsChaPv1(),
            _ when this == MsChaPv2 => onMsChaPv2(),
            _ => otherwise(Value)
        };

    public void Match(Action onPap, Action onChap, Action onMsChaPv1, Action onMsChaPv2, Action<string> otherwise)
    {
        if (this == Pap) onPap();
        else if (this == Chap) onChap();
        else if (this == MsChaPv1) onMsChaPv1();
        else if (this == MsChaPv2) onMsChaPv2();
        else otherwise(Value);
    }
}
