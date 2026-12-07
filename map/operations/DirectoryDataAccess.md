<!-- Generated file — do not edit; regenerated with the SDK. -->

# DirectoryDataAccess — operations

Accessor: `client.DirectoryDataAccess` · Source: `src/AmazonDirectoryService/Api/DirectoryDataAccess.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeDirectoryDataAccess

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDirectoryDataAccess(DescribeDirectoryDataAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDirectoryDataAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDirectoryDataAccessOperationRequest` | `src/AmazonDirectoryService/Requests/DirectoryDataAccess/DescribeDirectoryDataAccessOperationRequest.cs` |
| `XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi.cs` |
| `DescribeDirectoryDataAccessError` | `src/AmazonDirectoryService/Errors/DescribeDirectoryDataAccessError.cs` |

### DisableDirectoryDataAccess

- **Auth**: `options.Sigv4`
- **Signature**: `DisableDirectoryDataAccess(DisableDirectoryDataAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableDirectoryDataAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableDirectoryDataAccessOperationRequest` | `src/AmazonDirectoryService/Requests/DirectoryDataAccess/DisableDirectoryDataAccessOperationRequest.cs` |
| `XAmzTargetDisableDirectoryDataAccess` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDisableDirectoryDataAccess.cs` |
| `DisableDirectoryDataAccessError` | `src/AmazonDirectoryService/Errors/DisableDirectoryDataAccessError.cs` |

### EnableDirectoryDataAccess

- **Auth**: `options.Sigv4`
- **Signature**: `EnableDirectoryDataAccess(EnableDirectoryDataAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableDirectoryDataAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableDirectoryDataAccessOperationRequest` | `src/AmazonDirectoryService/Requests/DirectoryDataAccess/EnableDirectoryDataAccessOperationRequest.cs` |
| `XAmzTargetEnableDirectoryDataAccess` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetEnableDirectoryDataAccess.cs` |
| `EnableDirectoryDataAccessError` | `src/AmazonDirectoryService/Errors/EnableDirectoryDataAccessError.cs` |

