<!-- Generated file — do not edit; regenerated with the SDK. -->

# AdAssessment — operations

Accessor: `client.AdAssessment` · Source: `src/AmazonDirectoryService/Api/AdAssessment.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAdAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAdAssessment(DeleteAdAssessmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAdAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAdAssessmentOperationRequest` | `src/AmazonDirectoryService/Requests/AdAssessment/DeleteAdAssessmentOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonDirectoryService/Models/Enums/XAmzTarget.cs` |
| `DeleteAdAssessmentError` | `src/AmazonDirectoryService/Errors/DeleteAdAssessmentError.cs` |

### DescribeAdAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAdAssessment(DescribeAdAssessmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAdAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAdAssessmentOperationRequest` | `src/AmazonDirectoryService/Requests/AdAssessment/DescribeAdAssessmentOperationRequest.cs` |
| `XAmzTargetDescribeAdAssessment` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeAdAssessment.cs` |
| `DescribeAdAssessmentError` | `src/AmazonDirectoryService/Errors/DescribeAdAssessmentError.cs` |

### ListAdAssessments

- **Auth**: `options.Sigv4`
- **Signature**: `ListAdAssessments(ListAdAssessmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAdAssessmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAdAssessmentsOperationRequest` | `src/AmazonDirectoryService/Requests/AdAssessment/ListAdAssessmentsOperationRequest.cs` |
| `XAmzTargetListAdAssessments` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetListAdAssessments.cs` |
| `ListAdAssessmentsError` | `src/AmazonDirectoryService/Errors/ListAdAssessmentsError.cs` |

### StartAdAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `StartAdAssessment(StartAdAssessmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartAdAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAdAssessmentOperationRequest` | `src/AmazonDirectoryService/Requests/AdAssessment/StartAdAssessmentOperationRequest.cs` |
| `XAmzTargetStartAdAssessment` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetStartAdAssessment.cs` |
| `StartAdAssessmentError` | `src/AmazonDirectoryService/Errors/StartAdAssessmentError.cs` |

