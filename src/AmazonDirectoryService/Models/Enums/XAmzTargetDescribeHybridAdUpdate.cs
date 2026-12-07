using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeHybridAdUpdate>))]
public sealed class XAmzTargetDescribeHybridAdUpdate : OpenStringEnum<XAmzTargetDescribeHybridAdUpdate>
{
    private XAmzTargetDescribeHybridAdUpdate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeHybridAdUpdate DirectoryService20150416DescribeHybridAdUpdate = new(
        "DirectoryService_20150416.DescribeHybridADUpdate");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeHybridAdUpdate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeHybridAdUpdate => onDirectoryService20150416DescribeHybridAdUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeHybridAdUpdate, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DescribeHybridAdUpdate) onDirectoryService20150416DescribeHybridAdUpdate();
        else otherwise(Value);
    }
}
