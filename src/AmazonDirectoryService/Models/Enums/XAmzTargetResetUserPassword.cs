using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetResetUserPassword>))]
public sealed class XAmzTargetResetUserPassword : OpenStringEnum<XAmzTargetResetUserPassword>
{
    private XAmzTargetResetUserPassword(string value) : base(value)
    {
    }

    public static readonly XAmzTargetResetUserPassword DirectoryService20150416ResetUserPassword = new(
        "DirectoryService_20150416.ResetUserPassword");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ResetUserPassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416ResetUserPassword => onDirectoryService20150416ResetUserPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ResetUserPassword, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ResetUserPassword) onDirectoryService20150416ResetUserPassword();
        else otherwise(Value);
    }
}
