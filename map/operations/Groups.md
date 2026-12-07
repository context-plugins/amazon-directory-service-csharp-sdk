<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groups — operations

Accessor: `client.Groups` · Source: `src/AmazonDirectoryService/Api/Groups.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGroup

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `CreateGroupResult`
- **Error**: `ApiException<CreateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupRequest` | `src/AmazonDirectoryService/Requests/Groups/CreateGroupRequest.cs` |
| `GroupsCreateGroupRequest` | `src/AmazonDirectoryService/Models/GroupsCreateGroupRequest.cs` |
| `CreateGroupResult` | `src/AmazonDirectoryService/Models/CreateGroupResult.cs` |
| `CreateGroupError` | `src/AmazonDirectoryService/Errors/CreateGroupError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### DeleteGroup

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroup(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupRequest` | `src/AmazonDirectoryService/Requests/Groups/DeleteGroupRequest.cs` |
| `GroupsDeleteGroupRequest` | `src/AmazonDirectoryService/Models/GroupsDeleteGroupRequest.cs` |
| `DeleteGroupError` | `src/AmazonDirectoryService/Errors/DeleteGroupError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### DescribeGroup

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGroup(DescribeGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `DescribeGroupResult`
- **Error**: `ApiException<DescribeGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGroupRequest` | `src/AmazonDirectoryService/Requests/Groups/DescribeGroupRequest.cs` |
| `GroupsDescribeGroupRequest` | `src/AmazonDirectoryService/Models/GroupsDescribeGroupRequest.cs` |
| `DescribeGroupResult` | `src/AmazonDirectoryService/Models/DescribeGroupResult.cs` |
| `DescribeGroupError` | `src/AmazonDirectoryService/Errors/DescribeGroupError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### ListGroups

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `ListGroupsResult`
- **Error**: `ApiException<ListGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsRequest` | `src/AmazonDirectoryService/Requests/Groups/ListGroupsRequest.cs` |
| `GroupsListGroupsRequest` | `src/AmazonDirectoryService/Models/GroupsListGroupsRequest.cs` |
| `ListGroupsResult` | `src/AmazonDirectoryService/Models/ListGroupsResult.cs` |
| `ListGroupsError` | `src/AmazonDirectoryService/Errors/ListGroupsError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### SearchGroups

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SearchGroups(SearchGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `SearchGroupsResult`
- **Error**: `ApiException<SearchGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchGroupsRequest` | `src/AmazonDirectoryService/Requests/Groups/SearchGroupsRequest.cs` |
| `GroupsSearchGroupsRequest` | `src/AmazonDirectoryService/Models/GroupsSearchGroupsRequest.cs` |
| `SearchGroupsResult` | `src/AmazonDirectoryService/Models/SearchGroupsResult.cs` |
| `SearchGroupsError` | `src/AmazonDirectoryService/Errors/SearchGroupsError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### UpdateGroup

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGroup(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupRequest` | `src/AmazonDirectoryService/Requests/Groups/UpdateGroupRequest.cs` |
| `GroupsUpdateGroupRequest` | `src/AmazonDirectoryService/Models/GroupsUpdateGroupRequest.cs` |
| `UpdateGroupError` | `src/AmazonDirectoryService/Errors/UpdateGroupError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

