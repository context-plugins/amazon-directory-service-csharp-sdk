using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableClientAuthentication>))]
public sealed class XAmzTargetDisableClientAuthentication : OpenStringEnum<XAmzTargetDisableClientAuthentication>
{
    private XAmzTargetDisableClientAuthentication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableClientAuthentication DirectoryService20150416DisableClientAuthentication = new(
        "DirectoryService_20150416.DisableClientAuthentication");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DisableClientAuthentication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DisableClientAuthentication => onDirectoryService20150416DisableClientAuthentication(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DisableClientAuthentication, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DisableClientAuthentication) onDirectoryService20150416DisableClientAuthentication();
        else otherwise(Value);
    }
}
