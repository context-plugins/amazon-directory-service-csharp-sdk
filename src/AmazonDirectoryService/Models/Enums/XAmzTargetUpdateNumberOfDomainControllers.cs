using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateNumberOfDomainControllers>))]
public sealed class XAmzTargetUpdateNumberOfDomainControllers : OpenStringEnum<XAmzTargetUpdateNumberOfDomainControllers>
{
    private XAmzTargetUpdateNumberOfDomainControllers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateNumberOfDomainControllers DirectoryService20150416UpdateNumberOfDomainControllers = new(
        "DirectoryService_20150416.UpdateNumberOfDomainControllers");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416UpdateNumberOfDomainControllers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416UpdateNumberOfDomainControllers => onDirectoryService20150416UpdateNumberOfDomainControllers(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416UpdateNumberOfDomainControllers, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416UpdateNumberOfDomainControllers) onDirectoryService20150416UpdateNumberOfDomainControllers();
        else otherwise(Value);
    }
}
