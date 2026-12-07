using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The replication scope of the conditional forwarder. The only allowed value is Domain, which will replicate the conditional forwarder to all of the domain controllers for your Amazon Web Services directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplicationScope>))]
public sealed class ReplicationScope : OpenStringEnum<ReplicationScope>
{
    private ReplicationScope(string value) : base(value)
    {
    }

    public static readonly ReplicationScope Domain = new("Domain");

    public TResult Match<TResult>(Func<TResult> onDomain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Domain => onDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onDomain, Action<string> otherwise)
    {
        if (this == Domain) onDomain();
        else otherwise(Value);
    }
}
