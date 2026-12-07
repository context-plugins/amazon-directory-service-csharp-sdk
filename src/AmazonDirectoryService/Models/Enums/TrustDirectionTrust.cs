using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The trust relationship direction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustDirectionTrust>))]
public sealed class TrustDirectionTrust : OpenStringEnum<TrustDirectionTrust>
{
    private TrustDirectionTrust(string value) : base(value)
    {
    }

    public static readonly TrustDirectionTrust OneWayOutgoing = new("One-Way: Outgoing");

    public static readonly TrustDirectionTrust OneWayIncoming = new("One-Way: Incoming");

    public static readonly TrustDirectionTrust TwoWay = new("Two-Way");

    public TResult Match<TResult>(Func<TResult> onOneWayOutgoing,
        Func<TResult> onOneWayIncoming,
        Func<TResult> onTwoWay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneWayOutgoing => onOneWayOutgoing(),
            _ when this == OneWayIncoming => onOneWayIncoming(),
            _ when this == TwoWay => onTwoWay(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneWayOutgoing, Action onOneWayIncoming, Action onTwoWay, Action<string> otherwise)
    {
        if (this == OneWayOutgoing) onOneWayOutgoing();
        else if (this == OneWayIncoming) onOneWayIncoming();
        else if (this == TwoWay) onTwoWay();
        else otherwise(Value);
    }
}
