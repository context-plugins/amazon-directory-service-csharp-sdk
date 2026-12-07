<!-- Generated file — do not edit; regenerated with the SDK. -->

# CaEnrollmentPolicy — operations

Accessor: `client.CaEnrollmentPolicy` · Source: `src/AmazonDirectoryService/Api/CaEnrollmentPolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeCaEnrollmentPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCaEnrollmentPolicy(DescribeCaEnrollmentPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCaEnrollmentPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCaEnrollmentPolicyOperationRequest` | `src/AmazonDirectoryService/Requests/CaEnrollmentPolicy/DescribeCaEnrollmentPolicyOperationRequest.cs` |
| `XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi.cs` |
| `DescribeCaEnrollmentPolicyError` | `src/AmazonDirectoryService/Errors/DescribeCaEnrollmentPolicyError.cs` |

### DisableCaEnrollmentPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DisableCaEnrollmentPolicy(DisableCaEnrollmentPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableCaEnrollmentPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableCaEnrollmentPolicyOperationRequest` | `src/AmazonDirectoryService/Requests/CaEnrollmentPolicy/DisableCaEnrollmentPolicyOperationRequest.cs` |
| `XAmzTargetDisableCaEnrollmentPolicy` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDisableCaEnrollmentPolicy.cs` |
| `DisableCaEnrollmentPolicyError` | `src/AmazonDirectoryService/Errors/DisableCaEnrollmentPolicyError.cs` |

### EnableCaEnrollmentPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `EnableCaEnrollmentPolicy(EnableCaEnrollmentPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableCaEnrollmentPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableCaEnrollmentPolicyOperationRequest` | `src/AmazonDirectoryService/Requests/CaEnrollmentPolicy/EnableCaEnrollmentPolicyOperationRequest.cs` |
| `XAmzTargetEnableCaEnrollmentPolicy` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetEnableCaEnrollmentPolicy.cs` |
| `EnableCaEnrollmentPolicyError` | `src/AmazonDirectoryService/Errors/EnableCaEnrollmentPolicyError.cs` |

