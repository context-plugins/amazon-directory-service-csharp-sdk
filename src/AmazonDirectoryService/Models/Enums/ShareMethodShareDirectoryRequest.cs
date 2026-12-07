using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The method used when sharing a directory to determine whether the directory should be shared within your Amazon Web Services organization (ORGANIZATIONS) or with any Amazon Web Services account by sending a directory sharing request (HANDSHAKE).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShareMethodShareDirectoryRequest>))]
public sealed class ShareMethodShareDirectoryRequest : OpenStringEnum<ShareMethodShareDirectoryRequest>
{
    private ShareMethodShareDirectoryRequest(string value) : base(value)
    {
    }

    public static readonly ShareMethodShareDirectoryRequest Organizations = new("ORGANIZATIONS");

    public static readonly ShareMethodShareDirectoryRequest Handshake = new("HANDSHAKE");

    public TResult Match<TResult>(Func<TResult> onOrganizations,
        Func<TResult> onHandshake,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Organizations => onOrganizations(),
            _ when this == Handshake => onHandshake(),
            _ => otherwise(Value)
        };

    public void Match(Action onOrganizations, Action onHandshake, Action<string> otherwise)
    {
        if (this == Organizations) onOrganizations();
        else if (this == Handshake) onHandshake();
        else otherwise(Value);
    }
}
