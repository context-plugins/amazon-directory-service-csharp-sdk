using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableClientAuthentication>))]
public sealed class XAmzTargetEnableClientAuthentication : OpenStringEnum<XAmzTargetEnableClientAuthentication>
{
    private XAmzTargetEnableClientAuthentication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableClientAuthentication DirectoryService20150416EnableClientAuthentication = new(
        "DirectoryService_20150416.EnableClientAuthentication");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416EnableClientAuthentication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416EnableClientAuthentication => onDirectoryService20150416EnableClientAuthentication(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416EnableClientAuthentication, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416EnableClientAuthentication) onDirectoryService20150416EnableClientAuthentication();
        else otherwise(Value);
    }
}
