using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi>))]
public sealed class XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi : OpenStringEnum<XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi>
{
    private XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi DirectoryService20150416DescribeCaEnrollmentPolicy = new(
        "DirectoryService_20150416.DescribeCAEnrollmentPolicy");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeCaEnrollmentPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeCaEnrollmentPolicy => onDirectoryService20150416DescribeCaEnrollmentPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeCaEnrollmentPolicy, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DescribeCaEnrollmentPolicy) onDirectoryService20150416DescribeCaEnrollmentPolicy();
        else otherwise(Value);
    }
}
