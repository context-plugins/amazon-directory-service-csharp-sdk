<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsDirectoryService — operations

Accessor: `client.AwsDirectoryService` · Source: `src/AmazonDirectoryService/Api/AwsDirectoryService.cs` · 67 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptSharedDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptSharedDirectory(AcceptSharedDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AcceptSharedDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptSharedDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/AcceptSharedDirectoryOperationRequest.cs` |
| `XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi.cs` |
| `AcceptSharedDirectoryError` | `src/AmazonDirectoryService/Errors/AcceptSharedDirectoryError.cs` |

### AddIpRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `AddIpRoutes(AddIpRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddIpRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddIpRoutesOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/AddIpRoutesOperationRequest.cs` |
| `XAmzTargetAddIpRoutes` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetAddIpRoutes.cs` |
| `AddIpRoutesError` | `src/AmazonDirectoryService/Errors/AddIpRoutesError.cs` |

### AddRegion

- **Auth**: `options.Sigv4`
- **Signature**: `AddRegion(AddRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddRegionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddRegionOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/AddRegionOperationRequest.cs` |
| `XAmzTargetAddRegion` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetAddRegion.cs` |
| `AddRegionError` | `src/AmazonDirectoryService/Errors/AddRegionError.cs` |

### AddTagsToResource

- **Auth**: `options.Sigv4`
- **Signature**: `AddTagsToResource(AddTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddTagsToResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsToResourceOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/AddTagsToResourceOperationRequest.cs` |
| `XAmzTargetAddTagsToResource` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetAddTagsToResource.cs` |
| `AddTagsToResourceError` | `src/AmazonDirectoryService/Errors/AddTagsToResourceError.cs` |

### CancelSchemaExtension

- **Auth**: `options.Sigv4`
- **Signature**: `CancelSchemaExtension(CancelSchemaExtensionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelSchemaExtensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelSchemaExtensionOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CancelSchemaExtensionOperationRequest.cs` |
| `XAmzTargetCancelSchemaExtension` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCancelSchemaExtension.cs` |
| `CancelSchemaExtensionError` | `src/AmazonDirectoryService/Errors/CancelSchemaExtensionError.cs` |

### ConnectDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `ConnectDirectory(ConnectDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ConnectDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConnectDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ConnectDirectoryOperationRequest.cs` |
| `XAmzTargetConnectDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetConnectDirectory.cs` |
| `ConnectDirectoryError` | `src/AmazonDirectoryService/Errors/ConnectDirectoryError.cs` |

### CreateAlias

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAlias(CreateAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAliasOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateAliasOperationRequest.cs` |
| `XAmzTargetCreateAlias` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateAlias.cs` |
| `CreateAliasError` | `src/AmazonDirectoryService/Errors/CreateAliasError.cs` |

### CreateComputer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateComputer(CreateComputerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateComputerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateComputerOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateComputerOperationRequest.cs` |
| `XAmzTargetCreateComputer` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateComputer.cs` |
| `CreateComputerError` | `src/AmazonDirectoryService/Errors/CreateComputerError.cs` |

### CreateConditionalForwarder

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConditionalForwarder(CreateConditionalForwarderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateConditionalForwarderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConditionalForwarderOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateConditionalForwarderOperationRequest.cs` |
| `XAmzTargetCreateConditionalForwarder` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateConditionalForwarder.cs` |
| `CreateConditionalForwarderError` | `src/AmazonDirectoryService/Errors/CreateConditionalForwarderError.cs` |

### CreateDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDirectory(CreateDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateDirectoryOperationRequest.cs` |
| `XAmzTargetCreateDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateDirectory.cs` |
| `CreateDirectoryError` | `src/AmazonDirectoryService/Errors/CreateDirectoryError.cs` |

### CreateLogSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLogSubscription(CreateLogSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLogSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLogSubscriptionOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateLogSubscriptionOperationRequest.cs` |
| `XAmzTargetCreateLogSubscription` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateLogSubscription.cs` |
| `CreateLogSubscriptionError` | `src/AmazonDirectoryService/Errors/CreateLogSubscriptionError.cs` |

### CreateMicrosoftAd

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMicrosoftAd(CreateMicrosoftAdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateMicrosoftAdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMicrosoftAdOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateMicrosoftAdOperationRequest.cs` |
| `XAmzTargetCreateMicrosoftAd` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateMicrosoftAd.cs` |
| `CreateMicrosoftAdError` | `src/AmazonDirectoryService/Errors/CreateMicrosoftAdError.cs` |

### CreateSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSnapshot(CreateSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSnapshotOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateSnapshotOperationRequest.cs` |
| `XAmzTargetCreateSnapshot` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateSnapshot.cs` |
| `CreateSnapshotError` | `src/AmazonDirectoryService/Errors/CreateSnapshotError.cs` |

### CreateTrust

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrust(CreateTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTrustError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTrustOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateTrustOperationRequest.cs` |
| `XAmzTargetCreateTrust` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetCreateTrust.cs` |
| `CreateTrustError` | `src/AmazonDirectoryService/Errors/CreateTrustError.cs` |

### DeleteConditionalForwarder

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConditionalForwarder(DeleteConditionalForwarderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteConditionalForwarderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConditionalForwarderOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteConditionalForwarderOperationRequest.cs` |
| `XAmzTargetDeleteConditionalForwarder` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDeleteConditionalForwarder.cs` |
| `DeleteConditionalForwarderError` | `src/AmazonDirectoryService/Errors/DeleteConditionalForwarderError.cs` |

### DeleteDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDirectory(DeleteDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteDirectoryOperationRequest.cs` |
| `XAmzTargetDeleteDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDeleteDirectory.cs` |
| `DeleteDirectoryError` | `src/AmazonDirectoryService/Errors/DeleteDirectoryError.cs` |

### DeleteLogSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLogSubscription(DeleteLogSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLogSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLogSubscriptionOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteLogSubscriptionOperationRequest.cs` |
| `XAmzTargetDeleteLogSubscription` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDeleteLogSubscription.cs` |
| `DeleteLogSubscriptionError` | `src/AmazonDirectoryService/Errors/DeleteLogSubscriptionError.cs` |

### DeleteSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSnapshot(DeleteSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSnapshotOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteSnapshotOperationRequest.cs` |
| `XAmzTargetDeleteSnapshot` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDeleteSnapshot.cs` |
| `DeleteSnapshotError` | `src/AmazonDirectoryService/Errors/DeleteSnapshotError.cs` |

### DeleteTrust

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrust(DeleteTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTrustError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrustOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteTrustOperationRequest.cs` |
| `XAmzTargetDeleteTrust` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDeleteTrust.cs` |
| `DeleteTrustError` | `src/AmazonDirectoryService/Errors/DeleteTrustError.cs` |

### DeregisterCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterCertificate(DeregisterCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterCertificateOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DeregisterCertificateOperationRequest.cs` |
| `XAmzTargetDeregisterCertificate` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDeregisterCertificate.cs` |
| `DeregisterCertificateError` | `src/AmazonDirectoryService/Errors/DeregisterCertificateError.cs` |

### DeregisterEventTopic

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterEventTopic(DeregisterEventTopicOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterEventTopicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterEventTopicOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DeregisterEventTopicOperationRequest.cs` |
| `XAmzTargetDeregisterEventTopic` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDeregisterEventTopic.cs` |
| `DeregisterEventTopicError` | `src/AmazonDirectoryService/Errors/DeregisterEventTopicError.cs` |

### DescribeCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCertificate(DescribeCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCertificateOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeCertificateOperationRequest.cs` |
| `XAmzTargetDescribeCertificate` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeCertificate.cs` |
| `DescribeCertificateError` | `src/AmazonDirectoryService/Errors/DescribeCertificateError.cs` |

### DescribeClientAuthenticationSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClientAuthenticationSettings(DescribeClientAuthenticationSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeClientAuthenticationSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClientAuthenticationSettingsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeClientAuthenticationSettingsOperationRequest.cs` |
| `XAmzTargetDescribeClientAuthenticationSettings` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeClientAuthenticationSettings.cs` |
| `DescribeClientAuthenticationSettingsError` | `src/AmazonDirectoryService/Errors/DescribeClientAuthenticationSettingsError.cs` |

### DescribeConditionalForwarders

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConditionalForwarders(DescribeConditionalForwardersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeConditionalForwardersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConditionalForwardersOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeConditionalForwardersOperationRequest.cs` |
| `XAmzTargetDescribeConditionalForwarders` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeConditionalForwarders.cs` |
| `DescribeConditionalForwardersError` | `src/AmazonDirectoryService/Errors/DescribeConditionalForwardersError.cs` |

### DescribeDirectories

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDirectories(DescribeDirectoriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDirectoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDirectoriesOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeDirectoriesOperationRequest.cs` |
| `XAmzTargetDescribeDirectories` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeDirectories.cs` |
| `DescribeDirectoriesError` | `src/AmazonDirectoryService/Errors/DescribeDirectoriesError.cs` |

### DescribeDomainControllers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainControllers(DescribeDomainControllersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDomainControllersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainControllersOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeDomainControllersOperationRequest.cs` |
| `XAmzTargetDescribeDomainControllers` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeDomainControllers.cs` |
| `DescribeDomainControllersError` | `src/AmazonDirectoryService/Errors/DescribeDomainControllersError.cs` |

### DescribeEventTopics

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventTopics(DescribeEventTopicsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEventTopicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventTopicsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeEventTopicsOperationRequest.cs` |
| `XAmzTargetDescribeEventTopics` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeEventTopics.cs` |
| `DescribeEventTopicsError` | `src/AmazonDirectoryService/Errors/DescribeEventTopicsError.cs` |

### DescribeLdapsSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLdapsSettings(DescribeLdapsSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLdapsSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLdapsSettingsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeLdapsSettingsOperationRequest.cs` |
| `XAmzTargetDescribeLdapsSettings` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeLdapsSettings.cs` |
| `DescribeLdapsSettingsError` | `src/AmazonDirectoryService/Errors/DescribeLdapsSettingsError.cs` |

### DescribeRegions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRegions(DescribeRegionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeRegionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRegionsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeRegionsOperationRequest.cs` |
| `XAmzTargetDescribeRegions` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeRegions.cs` |
| `DescribeRegionsError` | `src/AmazonDirectoryService/Errors/DescribeRegionsError.cs` |

### DescribeSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSettings(DescribeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSettingsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeSettingsOperationRequest.cs` |
| `XAmzTargetDescribeSettings` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeSettings.cs` |
| `DescribeSettingsError` | `src/AmazonDirectoryService/Errors/DescribeSettingsError.cs` |

### DescribeSharedDirectories

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSharedDirectories(DescribeSharedDirectoriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeSharedDirectoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSharedDirectoriesOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeSharedDirectoriesOperationRequest.cs` |
| `XAmzTargetDescribeSharedDirectories` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeSharedDirectories.cs` |
| `DescribeSharedDirectoriesError` | `src/AmazonDirectoryService/Errors/DescribeSharedDirectoriesError.cs` |

### DescribeSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSnapshots(DescribeSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSnapshotsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeSnapshotsOperationRequest.cs` |
| `XAmzTargetDescribeSnapshots` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeSnapshots.cs` |
| `DescribeSnapshotsError` | `src/AmazonDirectoryService/Errors/DescribeSnapshotsError.cs` |

### DescribeTrusts

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrusts(DescribeTrustsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTrustsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTrustsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeTrustsOperationRequest.cs` |
| `XAmzTargetDescribeTrusts` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeTrusts.cs` |
| `DescribeTrustsError` | `src/AmazonDirectoryService/Errors/DescribeTrustsError.cs` |

### DescribeUpdateDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUpdateDirectory(DescribeUpdateDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeUpdateDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUpdateDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeUpdateDirectoryOperationRequest.cs` |
| `XAmzTargetDescribeUpdateDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDescribeUpdateDirectory.cs` |
| `DescribeUpdateDirectoryError` | `src/AmazonDirectoryService/Errors/DescribeUpdateDirectoryError.cs` |

### DisableClientAuthentication

- **Auth**: `options.Sigv4`
- **Signature**: `DisableClientAuthentication(DisableClientAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableClientAuthenticationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableClientAuthenticationOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableClientAuthenticationOperationRequest.cs` |
| `XAmzTargetDisableClientAuthentication` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDisableClientAuthentication.cs` |
| `DisableClientAuthenticationError` | `src/AmazonDirectoryService/Errors/DisableClientAuthenticationError.cs` |

### DisableLdaps

- **Auth**: `options.Sigv4`
- **Signature**: `DisableLdaps(DisableLdapsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableLdapsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableLdapsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableLdapsOperationRequest.cs` |
| `XAmzTargetDisableLdaps` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDisableLdaps.cs` |
| `DisableLdapsError` | `src/AmazonDirectoryService/Errors/DisableLdapsError.cs` |

### DisableRadius

- **Auth**: `options.Sigv4`
- **Signature**: `DisableRadius(DisableRadiusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableRadiusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableRadiusOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableRadiusOperationRequest.cs` |
| `XAmzTargetDisableRadius` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDisableRadius.cs` |
| `DisableRadiusError` | `src/AmazonDirectoryService/Errors/DisableRadiusError.cs` |

### DisableSso

- **Auth**: `options.Sigv4`
- **Signature**: `DisableSso(DisableSsoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableSsoError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableSsoOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableSsoOperationRequest.cs` |
| `XAmzTargetDisableSso` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetDisableSso.cs` |
| `DisableSsoError` | `src/AmazonDirectoryService/Errors/DisableSsoError.cs` |

### EnableClientAuthentication

- **Auth**: `options.Sigv4`
- **Signature**: `EnableClientAuthentication(EnableClientAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableClientAuthenticationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableClientAuthenticationOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableClientAuthenticationOperationRequest.cs` |
| `XAmzTargetEnableClientAuthentication` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetEnableClientAuthentication.cs` |
| `EnableClientAuthenticationError` | `src/AmazonDirectoryService/Errors/EnableClientAuthenticationError.cs` |

### EnableLdaps

- **Auth**: `options.Sigv4`
- **Signature**: `EnableLdaps(EnableLdapsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableLdapsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableLdapsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableLdapsOperationRequest.cs` |
| `XAmzTargetEnableLdaps` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetEnableLdaps.cs` |
| `EnableLdapsError` | `src/AmazonDirectoryService/Errors/EnableLdapsError.cs` |

### EnableRadius

- **Auth**: `options.Sigv4`
- **Signature**: `EnableRadius(EnableRadiusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableRadiusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableRadiusOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableRadiusOperationRequest.cs` |
| `XAmzTargetEnableRadius` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetEnableRadius.cs` |
| `EnableRadiusError` | `src/AmazonDirectoryService/Errors/EnableRadiusError.cs` |

### EnableSso

- **Auth**: `options.Sigv4`
- **Signature**: `EnableSso(EnableSsoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableSsoError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableSsoOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableSsoOperationRequest.cs` |
| `XAmzTargetEnableSso` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetEnableSso.cs` |
| `EnableSsoError` | `src/AmazonDirectoryService/Errors/EnableSsoError.cs` |

### GetDirectoryLimits

- **Auth**: `options.Sigv4`
- **Signature**: `GetDirectoryLimits(GetDirectoryLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDirectoryLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDirectoryLimitsRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/GetDirectoryLimitsRequest.cs` |
| `XAmzTargetGetDirectoryLimits` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetGetDirectoryLimits.cs` |
| `GetDirectoryLimitsError` | `src/AmazonDirectoryService/Errors/GetDirectoryLimitsError.cs` |

### GetSnapshotLimits

- **Auth**: `options.Sigv4`
- **Signature**: `GetSnapshotLimits(GetSnapshotLimitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetSnapshotLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSnapshotLimitsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/GetSnapshotLimitsOperationRequest.cs` |
| `XAmzTargetGetSnapshotLimits` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetGetSnapshotLimits.cs` |
| `GetSnapshotLimitsError` | `src/AmazonDirectoryService/Errors/GetSnapshotLimitsError.cs` |

### ListCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `ListCertificates(ListCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCertificatesOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ListCertificatesOperationRequest.cs` |
| `XAmzTargetListCertificates` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetListCertificates.cs` |
| `ListCertificatesError` | `src/AmazonDirectoryService/Errors/ListCertificatesError.cs` |

### ListIpRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `ListIpRoutes(ListIpRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListIpRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIpRoutesOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ListIpRoutesOperationRequest.cs` |
| `XAmzTargetListIpRoutes` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetListIpRoutes.cs` |
| `ListIpRoutesError` | `src/AmazonDirectoryService/Errors/ListIpRoutesError.cs` |

### ListLogSubscriptions

- **Auth**: `options.Sigv4`
- **Signature**: `ListLogSubscriptions(ListLogSubscriptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListLogSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLogSubscriptionsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ListLogSubscriptionsOperationRequest.cs` |
| `XAmzTargetListLogSubscriptions` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetListLogSubscriptions.cs` |
| `ListLogSubscriptionsError` | `src/AmazonDirectoryService/Errors/ListLogSubscriptionsError.cs` |

### ListSchemaExtensions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSchemaExtensions(ListSchemaExtensionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSchemaExtensionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSchemaExtensionsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ListSchemaExtensionsOperationRequest.cs` |
| `XAmzTargetListSchemaExtensions` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetListSchemaExtensions.cs` |
| `ListSchemaExtensionsError` | `src/AmazonDirectoryService/Errors/ListSchemaExtensionsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonDirectoryService/Errors/ListTagsForResourceError.cs` |

### RegisterCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCertificate(RegisterCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCertificateOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/RegisterCertificateOperationRequest.cs` |
| `XAmzTargetRegisterCertificate` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRegisterCertificate.cs` |
| `RegisterCertificateError` | `src/AmazonDirectoryService/Errors/RegisterCertificateError.cs` |

### RegisterEventTopic

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterEventTopic(RegisterEventTopicOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterEventTopicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterEventTopicOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/RegisterEventTopicOperationRequest.cs` |
| `XAmzTargetRegisterEventTopic` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRegisterEventTopic.cs` |
| `RegisterEventTopicError` | `src/AmazonDirectoryService/Errors/RegisterEventTopicError.cs` |

### RejectSharedDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `RejectSharedDirectory(RejectSharedDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RejectSharedDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectSharedDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/RejectSharedDirectoryOperationRequest.cs` |
| `XAmzTargetRejectSharedDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRejectSharedDirectory.cs` |
| `RejectSharedDirectoryError` | `src/AmazonDirectoryService/Errors/RejectSharedDirectoryError.cs` |

### RemoveIpRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveIpRoutes(RemoveIpRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveIpRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveIpRoutesOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/RemoveIpRoutesOperationRequest.cs` |
| `XAmzTargetRemoveIpRoutes` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRemoveIpRoutes.cs` |
| `RemoveIpRoutesError` | `src/AmazonDirectoryService/Errors/RemoveIpRoutesError.cs` |

### RemoveRegion

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveRegion(RemoveRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveRegionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveRegionOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/RemoveRegionOperationRequest.cs` |
| `XAmzTargetRemoveRegion` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRemoveRegion.cs` |
| `RemoveRegionError` | `src/AmazonDirectoryService/Errors/RemoveRegionError.cs` |

### RemoveTagsFromResource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTagsFromResource(RemoveTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveTagsFromResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsFromResourceOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/RemoveTagsFromResourceOperationRequest.cs` |
| `XAmzTargetRemoveTagsFromResource` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRemoveTagsFromResource.cs` |
| `RemoveTagsFromResourceError` | `src/AmazonDirectoryService/Errors/RemoveTagsFromResourceError.cs` |

### ResetUserPassword

- **Auth**: `options.Sigv4`
- **Signature**: `ResetUserPassword(ResetUserPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ResetUserPasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetUserPasswordOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ResetUserPasswordOperationRequest.cs` |
| `XAmzTargetResetUserPassword` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetResetUserPassword.cs` |
| `ResetUserPasswordError` | `src/AmazonDirectoryService/Errors/ResetUserPasswordError.cs` |

### RestoreFromSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreFromSnapshot(RestoreFromSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreFromSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreFromSnapshotOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/RestoreFromSnapshotOperationRequest.cs` |
| `XAmzTargetRestoreFromSnapshot` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetRestoreFromSnapshot.cs` |
| `RestoreFromSnapshotError` | `src/AmazonDirectoryService/Errors/RestoreFromSnapshotError.cs` |

### ShareDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `ShareDirectory(ShareDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ShareDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ShareDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/ShareDirectoryOperationRequest.cs` |
| `XAmzTargetShareDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetShareDirectory.cs` |
| `ShareDirectoryError` | `src/AmazonDirectoryService/Errors/ShareDirectoryError.cs` |

### StartSchemaExtension

- **Auth**: `options.Sigv4`
- **Signature**: `StartSchemaExtension(StartSchemaExtensionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartSchemaExtensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSchemaExtensionOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/StartSchemaExtensionOperationRequest.cs` |
| `XAmzTargetStartSchemaExtension` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetStartSchemaExtension.cs` |
| `StartSchemaExtensionError` | `src/AmazonDirectoryService/Errors/StartSchemaExtensionError.cs` |

### UnshareDirectory

- **Auth**: `options.Sigv4`
- **Signature**: `UnshareDirectory(UnshareDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnshareDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnshareDirectoryOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/UnshareDirectoryOperationRequest.cs` |
| `XAmzTargetUnshareDirectory` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUnshareDirectory.cs` |
| `UnshareDirectoryError` | `src/AmazonDirectoryService/Errors/UnshareDirectoryError.cs` |

### UpdateConditionalForwarder

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConditionalForwarder(UpdateConditionalForwarderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateConditionalForwarderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConditionalForwarderOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateConditionalForwarderOperationRequest.cs` |
| `XAmzTargetUpdateConditionalForwarder` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUpdateConditionalForwarder.cs` |
| `UpdateConditionalForwarderError` | `src/AmazonDirectoryService/Errors/UpdateConditionalForwarderError.cs` |

### UpdateDirectorySetup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDirectorySetup(UpdateDirectorySetupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDirectorySetupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDirectorySetupOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateDirectorySetupOperationRequest.cs` |
| `XAmzTargetUpdateDirectorySetup` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUpdateDirectorySetup.cs` |
| `UpdateDirectorySetupError` | `src/AmazonDirectoryService/Errors/UpdateDirectorySetupError.cs` |

### UpdateNumberOfDomainControllers

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNumberOfDomainControllers(UpdateNumberOfDomainControllersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateNumberOfDomainControllersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNumberOfDomainControllersOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateNumberOfDomainControllersOperationRequest.cs` |
| `XAmzTargetUpdateNumberOfDomainControllers` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUpdateNumberOfDomainControllers.cs` |
| `UpdateNumberOfDomainControllersError` | `src/AmazonDirectoryService/Errors/UpdateNumberOfDomainControllersError.cs` |

### UpdateRadius

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRadius(UpdateRadiusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateRadiusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRadiusOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateRadiusOperationRequest.cs` |
| `XAmzTargetUpdateRadius` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUpdateRadius.cs` |
| `UpdateRadiusError` | `src/AmazonDirectoryService/Errors/UpdateRadiusError.cs` |

### UpdateSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSettings(UpdateSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSettingsOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateSettingsOperationRequest.cs` |
| `XAmzTargetUpdateSettings` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUpdateSettings.cs` |
| `UpdateSettingsError` | `src/AmazonDirectoryService/Errors/UpdateSettingsError.cs` |

### UpdateTrust

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTrust(UpdateTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTrustError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTrustOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateTrustOperationRequest.cs` |
| `XAmzTargetUpdateTrust` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetUpdateTrust.cs` |
| `UpdateTrustError` | `src/AmazonDirectoryService/Errors/UpdateTrustError.cs` |

### VerifyTrust

- **Auth**: `options.Sigv4`
- **Signature**: `VerifyTrust(VerifyTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<VerifyTrustError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyTrustOperationRequest` | `src/AmazonDirectoryService/Requests/AwsDirectoryService/VerifyTrustOperationRequest.cs` |
| `XAmzTargetVerifyTrust` | `src/AmazonDirectoryService/Models/Enums/XAmzTargetVerifyTrust.cs` |
| `VerifyTrustError` | `src/AmazonDirectoryService/Errors/VerifyTrustError.cs` |

