using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The direction of the trust relationship.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustDirection>))]
public sealed class TrustDirection : OpenStringEnum<TrustDirection>
{
    private TrustDirection(string value) : base(value)
    {
    }

    public static readonly TrustDirection OneWayOutgoing = new("One-Way: Outgoing");

    public static readonly TrustDirection OneWayIncoming = new("One-Way: Incoming");

    public static readonly TrustDirection TwoWay = new("Two-Way");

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
