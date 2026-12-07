using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartAdAssessment>))]
public sealed class XAmzTargetStartAdAssessment : OpenStringEnum<XAmzTargetStartAdAssessment>
{
    private XAmzTargetStartAdAssessment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartAdAssessment DirectoryService20150416StartAdAssessment = new(
        "DirectoryService_20150416.StartADAssessment");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416StartAdAssessment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416StartAdAssessment => onDirectoryService20150416StartAdAssessment(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416StartAdAssessment, Action<string> otherwise)
    {
        if (this == DirectoryService20150416StartAdAssessment) onDirectoryService20150416StartAdAssessment();
        else otherwise(Value);
    }
}
