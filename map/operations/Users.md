<!-- Generated file — do not edit; regenerated with the SDK. -->

# Users — operations

Accessor: `client.Users` · Source: `src/AmazonDirectoryService/Api/Users.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUser

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `CreateUserResult`
- **Error**: `ApiException<CreateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserRequest` | `src/AmazonDirectoryService/Requests/Users/CreateUserRequest.cs` |
| `UsersCreateUserRequest` | `src/AmazonDirectoryService/Models/UsersCreateUserRequest.cs` |
| `CreateUserResult` | `src/AmazonDirectoryService/Models/CreateUserResult.cs` |
| `CreateUserError` | `src/AmazonDirectoryService/Errors/CreateUserError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### DeleteUser

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserRequest` | `src/AmazonDirectoryService/Requests/Users/DeleteUserRequest.cs` |
| `UsersDeleteUserRequest` | `src/AmazonDirectoryService/Models/UsersDeleteUserRequest.cs` |
| `DeleteUserError` | `src/AmazonDirectoryService/Errors/DeleteUserError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### DescribeUser

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUser(DescribeUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `DescribeUserResult`
- **Error**: `ApiException<DescribeUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserRequest` | `src/AmazonDirectoryService/Requests/Users/DescribeUserRequest.cs` |
| `UsersDescribeUserRequest` | `src/AmazonDirectoryService/Models/UsersDescribeUserRequest.cs` |
| `DescribeUserResult` | `src/AmazonDirectoryService/Models/DescribeUserResult.cs` |
| `DescribeUserError` | `src/AmazonDirectoryService/Errors/DescribeUserError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### DisableUser

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisableUser(DisableUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisableUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableUserRequest` | `src/AmazonDirectoryService/Requests/Users/DisableUserRequest.cs` |
| `UsersDisableUserRequest` | `src/AmazonDirectoryService/Models/UsersDisableUserRequest.cs` |
| `DisableUserError` | `src/AmazonDirectoryService/Errors/DisableUserError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### ListUsers

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUsers(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `ListUsersResult`
- **Error**: `ApiException<ListUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsersRequest` | `src/AmazonDirectoryService/Requests/Users/ListUsersRequest.cs` |
| `UsersListUsersRequest` | `src/AmazonDirectoryService/Models/UsersListUsersRequest.cs` |
| `ListUsersResult` | `src/AmazonDirectoryService/Models/ListUsersResult.cs` |
| `ListUsersError` | `src/AmazonDirectoryService/Errors/ListUsersError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### SearchUsers

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SearchUsers(SearchUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `SearchUsersResult`
- **Error**: `ApiException<SearchUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchUsersRequest` | `src/AmazonDirectoryService/Requests/Users/SearchUsersRequest.cs` |
| `UsersSearchUsersRequest` | `src/AmazonDirectoryService/Models/UsersSearchUsersRequest.cs` |
| `SearchUsersResult` | `src/AmazonDirectoryService/Models/SearchUsersResult.cs` |
| `SearchUsersError` | `src/AmazonDirectoryService/Errors/SearchUsersError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

### UpdateUser

- **Server group**: `DefaultAwsDirectoryServiceGroupmembershipsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUser(UpdateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DirectoryId`
- **Query params (wire ← C#)**: `DirectoryId` ← `DirectoryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetDirectoryUnavailableException([NotNullWhen(true)] out DirectoryUnavailableException? value)` [400] · `TryGetDsDataAccessDeniedException([NotNullWhen(true)] out DsDataAccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserRequest` | `src/AmazonDirectoryService/Requests/Users/UpdateUserRequest.cs` |
| `UsersUpdateUserRequest` | `src/AmazonDirectoryService/Models/UsersUpdateUserRequest.cs` |
| `UpdateUserError` | `src/AmazonDirectoryService/Errors/UpdateUserError.cs` |
| `DirectoryUnavailableException` | `src/AmazonDirectoryService/Models/DirectoryUnavailableException.cs` |
| `DsDataAccessDeniedException` | `src/AmazonDirectoryService/Models/DsDataAccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDirectoryService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDirectoryService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDirectoryService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDirectoryService/Models/InternalServerException.cs` |

