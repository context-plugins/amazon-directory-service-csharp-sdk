using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The network type for your domain. The default value is IPv4 or IPv6 based on the provided subnet capabilities.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTypeCreateMicrosoftAdRequest>))]
public sealed class NetworkTypeCreateMicrosoftAdRequest : OpenStringEnum<NetworkTypeCreateMicrosoftAdRequest>
{
    private NetworkTypeCreateMicrosoftAdRequest(string value) : base(value)
    {
    }

    public static readonly NetworkTypeCreateMicrosoftAdRequest DualStack = new("Dual-stack");

    public static readonly NetworkTypeCreateMicrosoftAdRequest IPv4 = new("IPv4");

    public static readonly NetworkTypeCreateMicrosoftAdRequest IPv6 = new("IPv6");

    public TResult Match<TResult>(Func<TResult> onDualStack,
        Func<TResult> onIPv4,
        Func<TResult> onIPv6,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DualStack => onDualStack(),
            _ when this == IPv4 => onIPv4(),
            _ when this == IPv6 => onIPv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onDualStack, Action onIPv4, Action onIPv6, Action<string> otherwise)
    {
        if (this == DualStack) onDualStack();
        else if (this == IPv4) onIPv4();
        else if (this == IPv6) onIPv6();
        else otherwise(Value);
    }
}
