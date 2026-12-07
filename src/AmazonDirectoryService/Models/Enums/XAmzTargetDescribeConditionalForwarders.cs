using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConditionalForwarders>))]
public sealed class XAmzTargetDescribeConditionalForwarders : OpenStringEnum<XAmzTargetDescribeConditionalForwarders>
{
    private XAmzTargetDescribeConditionalForwarders(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConditionalForwarders DirectoryService20150416DescribeConditionalForwarders = new(
        "DirectoryService_20150416.DescribeConditionalForwarders");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DescribeConditionalForwarders,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DirectoryService20150416DescribeConditionalForwarders => onDirectoryService20150416DescribeConditionalForwarders(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DescribeConditionalForwarders, Action<string> otherwise)
    {
        if (this ==
            DirectoryService20150416DescribeConditionalForwarders) onDirectoryService20150416DescribeConditionalForwarders();
        else otherwise(Value);
    }
}
