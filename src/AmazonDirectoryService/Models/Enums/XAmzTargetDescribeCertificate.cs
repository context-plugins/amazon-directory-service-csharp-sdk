using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCertificate>))]
public sealed class XAmzTargetDescribeCertificate : OpenStringEnum<XAmzTargetDescribeCertificate>
{
    private XAmzTargetDescribeCertificate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCertificate DirectoryService20150416DescribeCertificate = new(
        "DirectoryService_20150416.DescribeCertificate");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeCertificate => onDirectoryService20150416DescribeCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeCertificate, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeCertificate) onDirectoryService20150416DescribeCertificate();
        else otherwise(Value);
    }
}
