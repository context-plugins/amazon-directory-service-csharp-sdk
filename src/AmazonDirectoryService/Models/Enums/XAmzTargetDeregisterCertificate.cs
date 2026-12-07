using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeregisterCertificate>))]
public sealed class XAmzTargetDeregisterCertificate : OpenStringEnum<XAmzTargetDeregisterCertificate>
{
    private XAmzTargetDeregisterCertificate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeregisterCertificate DirectoryService20150416DeregisterCertificate = new(
        "DirectoryService_20150416.DeregisterCertificate");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeregisterCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DeregisterCertificate => onDirectoryService20150416DeregisterCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeregisterCertificate, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DeregisterCertificate) onDirectoryService20150416DeregisterCertificate();
        else otherwise(Value);
    }
}
