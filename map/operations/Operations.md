<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDirectoryService/Api/Operations.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHybridAd

- **Auth**: `options.Sigv4`
- **Signature**: `CreateHybridAd(CreateHybridAdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateHybridAdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateHybridAdOperationRequest` | `src/AmazonDirectoryService/Requests/Operations/CreateHybridAdOperationRequest.cs` |
| `XAmzTargetCreateHybridAd` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateHybridAd.cs` |
| `CreateHybridAdError` | `src/AmazonDirectoryService/Errors/CreateHybridAdError.cs` |

### DescribeHybridAdUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHybridAdUpdate(DescribeHybridAdUpdateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeHybridAdUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeHybridAdUpdateOperationRequest` | `src/AmazonDirectoryService/Requests/Operations/DescribeHybridAdUpdateOperationRequest.cs` |
| `XAmzTargetDescribeHybridAdUpdate` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeHybridAdUpdate.cs` |
| `DescribeHybridAdUpdateError` | `src/AmazonDirectoryService/Errors/DescribeHybridAdUpdateError.cs` |

### RestoreFromSnapshot2

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreFromSnapshot2(RestoreFromSnapshot2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreFromSnapshot2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreFromSnapshot2Request` | `src/AmazonDirectoryService/Requests/Operations/RestoreFromSnapshot2Request.cs` |
| `XAmzTargetRestoreFromSnapshot` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRestoreFromSnapshot.cs` |
| `RestoreFromSnapshot2Error` | `src/AmazonDirectoryService/Errors/RestoreFromSnapshot2Error.cs` |

### ShareDirectory2

- **Auth**: `options.Sigv4`
- **Signature**: `ShareDirectory2(ShareDirectory2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ShareDirectory2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ShareDirectory2Request` | `src/AmazonDirectoryService/Requests/Operations/ShareDirectory2Request.cs` |
| `XAmzTargetShareDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetShareDirectory.cs` |
| `ShareDirectory2Error` | `src/AmazonDirectoryService/Errors/ShareDirectory2Error.cs` |

### UnshareDirectory2

- **Auth**: `options.Sigv4`
- **Signature**: `UnshareDirectory2(UnshareDirectory2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnshareDirectory2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnshareDirectory2Request` | `src/AmazonDirectoryService/Requests/Operations/UnshareDirectory2Request.cs` |
| `XAmzTargetUnshareDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUnshareDirectory.cs` |
| `UnshareDirectory2Error` | `src/AmazonDirectoryService/Errors/UnshareDirectory2Error.cs` |

### UpdateHybridAd

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateHybridAd(UpdateHybridAdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateHybridAdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateHybridAdOperationRequest` | `src/AmazonDirectoryService/Requests/Operations/UpdateHybridAdOperationRequest.cs` |
| `XAmzTargetUpdateHybridAd` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUpdateHybridAd.cs` |
| `UpdateHybridAdError` | `src/AmazonDirectoryService/Errors/UpdateHybridAdError.cs` |

### VerifyTrust2

- **Auth**: `options.Sigv4`
- **Signature**: `VerifyTrust2(VerifyTrust2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<VerifyTrust2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyTrust2Request` | `src/AmazonDirectoryService/Requests/Operations/VerifyTrust2Request.cs` |
| `XAmzTargetVerifyTrust` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetVerifyTrust.cs` |
| `VerifyTrust2Error` | `src/AmazonDirectoryService/Errors/VerifyTrust2Error.cs` |

