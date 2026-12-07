<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groupmemberships — operations

Accessor: `client.Groupmemberships` · Source: `src/AmazonDirectoryService/Api/Groupmemberships.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddGroupMember

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddGroupMember(AddGroupMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddGroupMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddGroupMemberRequest` | `src/AmazonDirectoryService/Requests/Groupmemberships/AddGroupMemberRequest.cs` |
| `GroupMembershipsAddGroupMemberRequest` | `src/AmazonDirectoryService/Models/GroupMembershipsAddGroupMemberRequest.cs` |
| `AddGroupMemberError` | `src/AmazonDirectoryService/Errors/AddGroupMemberError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### ListGroupMembers

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupMembers(ListGroupMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `ListGroupMembersResult`
- **Error**: `ApiException<ListGroupMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupMembersRequest` | `src/AmazonDirectoryService/Requests/Groupmemberships/ListGroupMembersRequest.cs` |
| `GroupMembershipsListGroupMembersRequest` | `src/AmazonDirectoryService/Models/GroupMembershipsListGroupMembersRequest.cs` |
| `ListGroupMembersResult` | `src/AmazonDirectoryService/Models/ListGroupMembersResult.cs` |
| `ListGroupMembersError` | `src/AmazonDirectoryService/Errors/ListGroupMembersError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### ListGroupsForMember

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupsForMember(ListGroupsForMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `ListGroupsForMemberResult`
- **Error**: `ApiException<ListGroupsForMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsForMemberRequest` | `src/AmazonDirectoryService/Requests/Groupmemberships/ListGroupsForMemberRequest.cs` |
| `GroupMembershipsListGroupsForMemberRequest` | `src/AmazonDirectoryService/Models/GroupMembershipsListGroupsForMemberRequest.cs` |
| `ListGroupsForMemberResult` | `src/AmazonDirectoryService/Models/ListGroupsForMemberResult.cs` |
| `ListGroupsForMemberError` | `src/AmazonDirectoryService/Errors/ListGroupsForMemberError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### RemoveGroupMember

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveGroupMember(RemoveGroupMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveGroupMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveGroupMemberRequest` | `src/AmazonDirectoryService/Requests/Groupmemberships/RemoveGroupMemberRequest.cs` |
| `GroupMembershipsRemoveGroupMemberRequest` | `src/AmazonDirectoryService/Models/GroupMembershipsRemoveGroupMemberRequest.cs` |
| `RemoveGroupMemberError` | `src/AmazonDirectoryService/Errors/RemoveGroupMemberError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

