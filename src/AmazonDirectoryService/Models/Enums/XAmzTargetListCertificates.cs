using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCertificates>))]
public sealed class XAmzTargetListCertificates : OpenStringEnum<XAmzTargetListCertificates>
{
    private XAmzTargetListCertificates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCertificates DirectoryService20150416ListCertificates = new(
        "DirectoryService_20150416.ListCertificates");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ListCertificates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416ListCertificates => onDirectoryService20150416ListCertificates(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ListCertificates, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ListCertificates) onDirectoryService20150416ListCertificates();
        else otherwise(Value);
    }
}
