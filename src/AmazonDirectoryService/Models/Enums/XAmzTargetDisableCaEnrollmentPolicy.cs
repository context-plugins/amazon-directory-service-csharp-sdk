using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableCaEnrollmentPolicy>))]
public sealed class XAmzTargetDisableCaEnrollmentPolicy : OpenStringEnum<XAmzTargetDisableCaEnrollmentPolicy>
{
    private XAmzTargetDisableCaEnrollmentPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableCaEnrollmentPolicy DirectoryService20150416DisableCaEnrollmentPolicy = new(
        "DirectoryService_20150416.DisableCAEnrollmentPolicy");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DisableCaEnrollmentPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DisableCaEnrollmentPolicy => onDirectoryService20150416DisableCaEnrollmentPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DisableCaEnrollmentPolicy, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DisableCaEnrollmentPolicy) onDirectoryService20150416DisableCaEnrollmentPolicy();
        else otherwise(Value);
    }
}
