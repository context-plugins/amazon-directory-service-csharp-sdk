using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDomainControllers>))]
public sealed class XAmzTargetDescribeDomainControllers : OpenStringEnum<XAmzTargetDescribeDomainControllers>
{
    private XAmzTargetDescribeDomainControllers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDomainControllers DirectoryService20150416DescribeDomainControllers = new(
        "DirectoryService_20150416.DescribeDomainControllers");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeDomainControllers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeDomainControllers => onDirectoryService20150416DescribeDomainControllers(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeDomainControllers, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DescribeDomainControllers) onDirectoryService20150416DescribeDomainControllers();
        else otherwise(Value);
    }
}
