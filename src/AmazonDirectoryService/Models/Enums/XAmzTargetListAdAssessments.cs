using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAdAssessments>))]
public sealed class XAmzTargetListAdAssessments : OpenStringEnum<XAmzTargetListAdAssessments>
{
    private XAmzTargetListAdAssessments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAdAssessments DirectoryService20150416ListAdAssessments = new(
        "DirectoryService_20150416.ListADAssessments");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416ListAdAssessments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416ListAdAssessments => onDirectoryService20150416ListAdAssessments(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416ListAdAssessments, Action<string> otherwise)
    {
        if (this == DirectoryService20150416ListAdAssessments) onDirectoryService20150416ListAdAssessments();
        else otherwise(Value);
    }
}
