using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableCaEnrollmentPolicy>))]
public sealed class XAmzTargetEnableCaEnrollmentPolicy : OpenStringEnum<XAmzTargetEnableCaEnrollmentPolicy>
{
    private XAmzTargetEnableCaEnrollmentPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableCaEnrollmentPolicy DirectoryService20150416EnableCaEnrollmentPolicy = new(
        "DirectoryService_20150416.EnableCAEnrollmentPolicy");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416EnableCaEnrollmentPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416EnableCaEnrollmentPolicy => onDirectoryService20150416EnableCaEnrollmentPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416EnableCaEnrollmentPolicy, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416EnableCaEnrollmentPolicy) onDirectoryService20150416EnableCaEnrollmentPolicy();
        else otherwise(Value);
    }
}
