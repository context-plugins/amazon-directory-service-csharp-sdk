using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Network type of the directory in the directory owner account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTypeOwnerDirectoryDescription>))]
public sealed class NetworkTypeOwnerDirectoryDescription : OpenStringEnum<NetworkTypeOwnerDirectoryDescription>
{
    private NetworkTypeOwnerDirectoryDescription(string value) : base(value)
    {
    }

    public static readonly NetworkTypeOwnerDirectoryDescription DualStack = new("Dual-stack");

    public static readonly NetworkTypeOwnerDirectoryDescription IPv4 = new("IPv4");

    public static readonly NetworkTypeOwnerDirectoryDescription IPv6 = new("IPv6");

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
