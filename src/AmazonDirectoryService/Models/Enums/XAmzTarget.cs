using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget DirectoryService20150416DeleteAdAssessment = new(
        "DirectoryService_20150416.DeleteADAssessment");

    public TResult Match<TResult>(Func<TResult> onDirectoryService20150416DeleteAdAssessment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectoryService20150416DeleteAdAssessment => onDirectoryService20150416DeleteAdAssessment(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectoryService20150416DeleteAdAssessment, Action<string> otherwise)
    {
        if (this == DirectoryService20150416DeleteAdAssessment) onDirectoryService20150416DeleteAdAssessment();
        else otherwise(Value);
    }
}
