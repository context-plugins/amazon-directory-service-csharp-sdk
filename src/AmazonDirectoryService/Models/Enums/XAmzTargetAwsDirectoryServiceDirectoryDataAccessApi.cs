using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi>))]
public sealed class XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi : OpenStringEnum<XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi>
{
    private XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi DirectoryService20150416DescribeDirectoryDataAccess = new(
        "DirectoryService_20150416.DescribeDirectoryDataAccess");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeDirectoryDataAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeDirectoryDataAccess => onDirectoryService20150416DescribeDirectoryDataAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeDirectoryDataAccess, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DescribeDirectoryDataAccess) onDirectoryService20150416DescribeDirectoryDataAccess();
        else otherwise(Value);
    }
}
