using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterCertificate>))]
public sealed class XAmzTargetRegisterCertificate : OpenStringEnum<XAmzTargetRegisterCertificate>
{
    private XAmzTargetRegisterCertificate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterCertificate DirectoryService20150416RegisterCertificate = new(
        "DirectoryService_20150416.RegisterCertificate");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416RegisterCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416RegisterCertificate => onDirectoryService20150416RegisterCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416RegisterCertificate, Action<string> otherwise)
    {
        if (this == DirectoryService20150416RegisterCertificate) onDirectoryService20150416RegisterCertificate();
        else otherwise(Value);
    }
}
