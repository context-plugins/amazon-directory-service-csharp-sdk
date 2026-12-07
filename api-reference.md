# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDirectoryServiceClient](src/AmazonDirectoryService/AmazonDirectoryServiceClient.cs)

## AdAssessment

> Source: [AdAssessment](src/AmazonDirectoryService/Api/AdAssessment.cs)

<details>
<summary><code>Task DeleteAdAssessment(DeleteAdAssessmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a directory assessment and all associated data. This operation permanently removes the assessment results, validation reports, and configuration information. You cannot delete system-initiated assessments. You can delete customer-created assessments even if they are in progress.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdAssessment.DeleteAdAssessment(new DeleteAdAssessmentOperationRequest
    {
        XAmzTarget = XAmzTarget.DirectoryService20150416DeleteAdAssessment,
    });
}
catch (ApiException<DeleteAdAssessmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAdAssessmentOperationRequest](src/AmazonDirectoryService/Requests/AdAssessment/DeleteAdAssessmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteAdAssessmentError](src/AmazonDirectoryService/Errors/DeleteAdAssessmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAdAssessment(DescribeAdAssessmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a directory assessment, including its current status, validation results, and configuration details. Use this operation to monitor assessment progress and review results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdAssessment.DescribeAdAssessment(new DescribeAdAssessmentOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAdAssessment.DirectoryService20150416DescribeAdAssessment,
    });
}
catch (ApiException<DescribeAdAssessmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAdAssessmentOperationRequest](src/AmazonDirectoryService/Requests/AdAssessment/DescribeAdAssessmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeAdAssessmentError](src/AmazonDirectoryService/Errors/DescribeAdAssessmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAdAssessments(ListAdAssessmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of directory assessments for the specified directory or all assessments in your account. Use this operation to monitor assessment status and manage multiple assessments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdAssessment.ListAdAssessments(new ListAdAssessmentsOperationRequest
    {
        XAmzTarget = XAmzTargetListAdAssessments.DirectoryService20150416ListAdAssessments,
    });
}
catch (ApiException<ListAdAssessmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAdAssessmentsOperationRequest](src/AmazonDirectoryService/Requests/AdAssessment/ListAdAssessmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListAdAssessmentsError](src/AmazonDirectoryService/Errors/ListAdAssessmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartAdAssessment(StartAdAssessmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a directory assessment to validate your self-managed AD environment for hybrid domain join. The assessment checks compatibility and connectivity of the self-managed AD environment. A directory assessment is automatically created when you create a hybrid directory. There are two types of assessments: CUSTOMER and SYSTEM. Your Amazon Web Services account has a limit of 100 CUSTOMER directory assessments. The assessment process typically takes 30 minutes or more to complete. The assessment process is asynchronous and you can monitor it with DescribeADAssessment. The InstanceIds must have a one-to-one correspondence with CustomerDnsIps, meaning that if the IP address for instance i-10243410 is 10.24.34.100 and the IP address for instance i-10243420 is 10.24.34.200, then the input arrays must maintain the same order relationship, either [10.24.34.100, 10.24.34.200] paired with [i-10243410, i-10243420] or [10.24.34.200, 10.24.34.100] paired with [i-10243420, i-10243410]. Note: You must provide exactly one DirectoryId or AssessmentConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdAssessment.StartAdAssessment(new StartAdAssessmentOperationRequest
    {
        XAmzTarget = XAmzTargetStartAdAssessment.DirectoryService20150416StartAdAssessment,
    });
}
catch (ApiException<StartAdAssessmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAdAssessmentOperationRequest](src/AmazonDirectoryService/Requests/AdAssessment/StartAdAssessmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[StartAdAssessmentError](src/AmazonDirectoryService/Errors/StartAdAssessmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AwsDirectoryService

> Source: [AwsDirectoryService](src/AmazonDirectoryService/Api/AwsDirectoryService.cs)

<details>
<summary><code>Task AcceptSharedDirectory(AcceptSharedDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts a directory sharing request that was sent from the directory owner account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.AcceptSharedDirectory(new AcceptSharedDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi.DirectoryService20150416AcceptSharedDirectory,
    });
}
catch (ApiException<AcceptSharedDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptSharedDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/AcceptSharedDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[AcceptSharedDirectoryError](src/AmazonDirectoryService/Errors/AcceptSharedDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddIpRoutes(AddIpRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

If the DNS server for your self-managed domain uses a publicly addressable IP address, you must add a CIDR address block to correctly route traffic to and from your Microsoft AD on Amazon Web Services. AddIpRoutes adds this address block. You can also use AddIpRoutes to facilitate routing traffic that uses public IP ranges from your Microsoft AD on Amazon Web Services to a peer VPC. Before you call AddIpRoutes, ensure that all of the required permissions have been explicitly granted through a policy. For details about what permissions are required to run the AddIpRoutes operation, see Directory Service API Permissions: Actions, Resources, and Conditions Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.AddIpRoutes(new AddIpRoutesOperationRequest
    {
        XAmzTarget = XAmzTargetAddIpRoutes.DirectoryService20150416AddIpRoutes,
    });
}
catch (ApiException<AddIpRoutesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddIpRoutesOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/AddIpRoutesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[AddIpRoutesError](src/AmazonDirectoryService/Errors/AddIpRoutesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddRegion(AddRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds two domain controllers in the specified Region for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.AddRegion(new AddRegionOperationRequest
    {
        XAmzTarget = XAmzTargetAddRegion.DirectoryService20150416AddRegion,
    });
}
catch (ApiException<AddRegionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddRegionOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/AddRegionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[AddRegionError](src/AmazonDirectoryService/Errors/AddRegionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddTagsToResource(AddTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or overwrites one or more tags for the specified directory. Each directory can have a maximum of 50 tags. Each tag consists of a key and optional value. Tag keys must be unique to each resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.AddTagsToResource(new AddTagsToResourceOperationRequest
    {
        XAmzTarget = XAmzTargetAddTagsToResource.DirectoryService20150416AddTagsToResource,
    });
}
catch (ApiException<AddTagsToResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsToResourceOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/AddTagsToResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[AddTagsToResourceError](src/AmazonDirectoryService/Errors/AddTagsToResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CancelSchemaExtension(CancelSchemaExtensionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an in-progress schema extension to a Microsoft AD directory. Once a schema extension has started replicating to all domain controllers, the task can no longer be canceled. A schema extension can be canceled during any of the following states; Initializing, CreatingSnapshot, and UpdatingSchema.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CancelSchemaExtension(new CancelSchemaExtensionOperationRequest
    {
        XAmzTarget = XAmzTargetCancelSchemaExtension.DirectoryService20150416CancelSchemaExtension,
    });
}
catch (ApiException<CancelSchemaExtensionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelSchemaExtensionOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CancelSchemaExtensionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CancelSchemaExtensionError](src/AmazonDirectoryService/Errors/CancelSchemaExtensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConnectDirectory(ConnectDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an AD Connector to connect to a self-managed directory. Before you call ConnectDirectory, ensure that all of the required permissions have been explicitly granted through a policy. For details about what permissions are required to run the ConnectDirectory operation, see Directory Service API Permissions: Actions, Resources, and Conditions Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ConnectDirectory(new ConnectDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetConnectDirectory.DirectoryService20150416ConnectDirectory,
    });
}
catch (ApiException<ConnectDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConnectDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ConnectDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ConnectDirectoryError](src/AmazonDirectoryService/Errors/ConnectDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateAlias(CreateAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an alias for a directory and assigns the alias to the directory. The alias is used to construct the access URL for the directory, such as http://.awsapps.com. After an alias has been created, it cannot be deleted or reused, so this operation should only be used when absolutely necessary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateAlias(new CreateAliasOperationRequest
    {
        XAmzTarget = XAmzTargetCreateAlias.DirectoryService20150416CreateAlias,
    });
}
catch (ApiException<CreateAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAliasOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateAliasOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateAliasError](src/AmazonDirectoryService/Errors/CreateAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateComputer(CreateComputerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Active Directory computer object in the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateComputer(new CreateComputerOperationRequest
    {
        XAmzTarget = XAmzTargetCreateComputer.DirectoryService20150416CreateComputer,
    });
}
catch (ApiException<CreateComputerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateComputerOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateComputerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateComputerError](src/AmazonDirectoryService/Errors/CreateComputerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateConditionalForwarder(CreateConditionalForwarderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a conditional forwarder associated with your Amazon Web Services directory. Conditional forwarders are required in order to set up a trust relationship with another domain. The conditional forwarder points to the trusted domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateConditionalForwarder(new CreateConditionalForwarderOperationRequest
    {
        XAmzTarget = XAmzTargetCreateConditionalForwarder.DirectoryService20150416CreateConditionalForwarder,
    });
}
catch (ApiException<CreateConditionalForwarderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConditionalForwarderOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateConditionalForwarderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateConditionalForwarderError](src/AmazonDirectoryService/Errors/CreateConditionalForwarderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDirectory(CreateDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Simple AD directory. For more information, see Simple Active Directory in the Directory Service Admin Guide. Before you call CreateDirectory, ensure that all of the required permissions have been explicitly granted through a policy. For details about what permissions are required to run the CreateDirectory operation, see Directory Service API Permissions: Actions, Resources, and Conditions Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateDirectory(new CreateDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetCreateDirectory.DirectoryService20150416CreateDirectory,
    });
}
catch (ApiException<CreateDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateDirectoryError](src/AmazonDirectoryService/Errors/CreateDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateLogSubscription(CreateLogSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a subscription to forward real-time Directory Service domain controller security logs to the specified Amazon CloudWatch log group in your Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateLogSubscription(new CreateLogSubscriptionOperationRequest
    {
        XAmzTarget = XAmzTargetCreateLogSubscription.DirectoryService20150416CreateLogSubscription,
    });
}
catch (ApiException<CreateLogSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLogSubscriptionOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateLogSubscriptionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateLogSubscriptionError](src/AmazonDirectoryService/Errors/CreateLogSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateMicrosoftAd(CreateMicrosoftAdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Microsoft AD directory in the Amazon Web Services Cloud. For more information, see Managed Microsoft AD in the Directory Service Admin Guide. Before you call CreateMicrosoftAD, ensure that all of the required permissions have been explicitly granted through a policy. For details about what permissions are required to run the CreateMicrosoftAD operation, see Directory Service API Permissions: Actions, Resources, and Conditions Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateMicrosoftAd(new CreateMicrosoftAdOperationRequest
    {
        XAmzTarget = XAmzTargetCreateMicrosoftAd.DirectoryService20150416CreateMicrosoftAd,
    });
}
catch (ApiException<CreateMicrosoftAdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMicrosoftAdOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateMicrosoftAdOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateMicrosoftAdError](src/AmazonDirectoryService/Errors/CreateMicrosoftAdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateSnapshot(CreateSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a snapshot of a Simple AD or Microsoft AD directory in the Amazon Web Services cloud. You cannot take snapshots of AD Connector directories.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateSnapshot(new CreateSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetCreateSnapshot.DirectoryService20150416CreateSnapshot,
    });
}
catch (ApiException<CreateSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSnapshotOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateSnapshotError](src/AmazonDirectoryService/Errors/CreateSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateTrust(CreateTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Directory Service for Microsoft Active Directory allows you to configure trust relationships. For example, you can establish a trust between your Managed Microsoft AD directory, and your existing self-managed Microsoft Active Directory. This would allow you to provide users and groups access to resources in either domain, with a single set of credentials. This action initiates the creation of the Amazon Web Services side of a trust relationship between an Managed Microsoft AD directory and an external domain. You can create either a forest trust or an external trust.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.CreateTrust(new CreateTrustOperationRequest
    {
        XAmzTarget = XAmzTargetCreateTrust.DirectoryService20150416CreateTrust,
    });
}
catch (ApiException<CreateTrustError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTrustOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/CreateTrustOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateTrustError](src/AmazonDirectoryService/Errors/CreateTrustError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteConditionalForwarder(DeleteConditionalForwarderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a conditional forwarder that has been set up for your Amazon Web Services directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DeleteConditionalForwarder(new DeleteConditionalForwarderOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteConditionalForwarder.DirectoryService20150416DeleteConditionalForwarder,
    });
}
catch (ApiException<DeleteConditionalForwarderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConditionalForwarderOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteConditionalForwarderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteConditionalForwarderError](src/AmazonDirectoryService/Errors/DeleteConditionalForwarderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDirectory(DeleteDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Directory Service directory. Before you call DeleteDirectory, ensure that all of the required permissions have been explicitly granted through a policy. For details about what permissions are required to run the DeleteDirectory operation, see Directory Service API Permissions: Actions, Resources, and Conditions Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DeleteDirectory(new DeleteDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDirectory.DirectoryService20150416DeleteDirectory,
    });
}
catch (ApiException<DeleteDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteDirectoryError](src/AmazonDirectoryService/Errors/DeleteDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLogSubscription(DeleteLogSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified log subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DeleteLogSubscription(new DeleteLogSubscriptionOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLogSubscription.DirectoryService20150416DeleteLogSubscription,
    });
}
catch (ApiException<DeleteLogSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLogSubscriptionOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteLogSubscriptionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteLogSubscriptionError](src/AmazonDirectoryService/Errors/DeleteLogSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSnapshot(DeleteSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a directory snapshot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DeleteSnapshot(new DeleteSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteSnapshot.DirectoryService20150416DeleteSnapshot,
    });
}
catch (ApiException<DeleteSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSnapshotOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteSnapshotError](src/AmazonDirectoryService/Errors/DeleteSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTrust(DeleteTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing trust relationship between your Managed Microsoft AD directory and an external domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DeleteTrust(new DeleteTrustOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTrust.DirectoryService20150416DeleteTrust,
    });
}
catch (ApiException<DeleteTrustError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTrustOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DeleteTrustOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteTrustError](src/AmazonDirectoryService/Errors/DeleteTrustError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeregisterCertificate(DeregisterCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes from the system the certificate that was registered for secure LDAP or client certificate authentication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DeregisterCertificate(new DeregisterCertificateOperationRequest
    {
        XAmzTarget = XAmzTargetDeregisterCertificate.DirectoryService20150416DeregisterCertificate,
    });
}
catch (ApiException<DeregisterCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterCertificateOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DeregisterCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeregisterCertificateError](src/AmazonDirectoryService/Errors/DeregisterCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeregisterEventTopic(DeregisterEventTopicOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified directory as a publisher to the specified Amazon SNS topic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DeregisterEventTopic(new DeregisterEventTopicOperationRequest
    {
        XAmzTarget = XAmzTargetDeregisterEventTopic.DirectoryService20150416DeregisterEventTopic,
    });
}
catch (ApiException<DeregisterEventTopicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterEventTopicOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DeregisterEventTopicOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeregisterEventTopicError](src/AmazonDirectoryService/Errors/DeregisterEventTopicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCertificate(DescribeCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays information about the certificate registered for secure LDAP or client certificate authentication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeCertificate(new DescribeCertificateOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeCertificate.DirectoryService20150416DescribeCertificate,
    });
}
catch (ApiException<DescribeCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCertificateOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeCertificateError](src/AmazonDirectoryService/Errors/DescribeCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeClientAuthenticationSettings(DescribeClientAuthenticationSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the type of client authentication for the specified directory, if the type is specified. If no type is specified, information about all client authentication types that are supported for the specified directory is retrieved. Currently, only SmartCard is supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeClientAuthenticationSettings(
        new DescribeClientAuthenticationSettingsOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeClientAuthenticationSettings.DirectoryService20150416DescribeClientAuthenticationSettings,
        });
}
catch (ApiException<DescribeClientAuthenticationSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClientAuthenticationSettingsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeClientAuthenticationSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeClientAuthenticationSettingsError](src/AmazonDirectoryService/Errors/DescribeClientAuthenticationSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeConditionalForwarders(DescribeConditionalForwardersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains information about the conditional forwarders for this account. If no input parameters are provided for RemoteDomainNames, this request describes all conditional forwarders for the specified directory ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeConditionalForwarders(new DescribeConditionalForwardersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeConditionalForwarders.DirectoryService20150416DescribeConditionalForwarders,
    });
}
catch (ApiException<DescribeConditionalForwardersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConditionalForwardersOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeConditionalForwardersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeConditionalForwardersError](src/AmazonDirectoryService/Errors/DescribeConditionalForwardersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDirectories(DescribeDirectoriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains information about the directories that belong to this account. You can retrieve information about specific directories by passing the directory identifiers in the DirectoryIds parameter. Otherwise, all directories that belong to the current account are returned. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the DescribeDirectoriesResult.NextToken member contains a token that you pass in the next call to DescribeDirectories to retrieve the next set of items. You can also specify a maximum number of return results with the Limit parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeDirectories(new DescribeDirectoriesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDirectories.DirectoryService20150416DescribeDirectories,
    });
}
catch (ApiException<DescribeDirectoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDirectoriesOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeDirectoriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeDirectoriesError](src/AmazonDirectoryService/Errors/DescribeDirectoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDomainControllers(DescribeDomainControllersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides information about any domain controllers in your directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeDomainControllers(new DescribeDomainControllersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDomainControllers.DirectoryService20150416DescribeDomainControllers,
    });
}
catch (ApiException<DescribeDomainControllersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainControllersOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeDomainControllersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainControllersError](src/AmazonDirectoryService/Errors/DescribeDomainControllersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventTopics(DescribeEventTopicsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains information about which Amazon SNS topics receive status messages from the specified directory. If no input parameters are provided, such as DirectoryId or TopicName, this request describes all of the associations in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeEventTopics(new DescribeEventTopicsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventTopics.DirectoryService20150416DescribeEventTopics,
    });
}
catch (ApiException<DescribeEventTopicsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventTopicsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeEventTopicsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeEventTopicsError](src/AmazonDirectoryService/Errors/DescribeEventTopicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLdapsSettings(DescribeLdapsSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the status of LDAP security for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeLdapsSettings(new DescribeLdapsSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLdapsSettings.DirectoryService20150416DescribeLdapsSettings,
    });
}
catch (ApiException<DescribeLdapsSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLdapsSettingsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeLdapsSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeLdapsSettingsError](src/AmazonDirectoryService/Errors/DescribeLdapsSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRegions(DescribeRegionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides information about the Regions that are configured for multi-Region replication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeRegions(new DescribeRegionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRegions.DirectoryService20150416DescribeRegions,
    });
}
catch (ApiException<DescribeRegionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRegionsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeRegionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeRegionsError](src/AmazonDirectoryService/Errors/DescribeRegionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSettings(DescribeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the configurable settings for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeSettings(new DescribeSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeSettings.DirectoryService20150416DescribeSettings,
    });
}
catch (ApiException<DescribeSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSettingsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeSettingsError](src/AmazonDirectoryService/Errors/DescribeSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSharedDirectories(DescribeSharedDirectoriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the shared directories in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeSharedDirectories(new DescribeSharedDirectoriesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeSharedDirectories.DirectoryService20150416DescribeSharedDirectories,
    });
}
catch (ApiException<DescribeSharedDirectoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSharedDirectoriesOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeSharedDirectoriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeSharedDirectoriesError](src/AmazonDirectoryService/Errors/DescribeSharedDirectoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSnapshots(DescribeSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains information about the directory snapshots that belong to this account. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the DescribeSnapshots.NextToken member contains a token that you pass in the next call to DescribeSnapshots to retrieve the next set of items. You can also specify a maximum number of return results with the Limit parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeSnapshots(new DescribeSnapshotsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeSnapshots.DirectoryService20150416DescribeSnapshots,
    });
}
catch (ApiException<DescribeSnapshotsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSnapshotsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeSnapshotsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeSnapshotsError](src/AmazonDirectoryService/Errors/DescribeSnapshotsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTrusts(DescribeTrustsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains information about the trust relationships for this account. If no input parameters are provided, such as DirectoryId or TrustIds, this request describes all the trust relationships belonging to the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeTrusts(new DescribeTrustsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTrusts.DirectoryService20150416DescribeTrusts,
    });
}
catch (ApiException<DescribeTrustsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTrustsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeTrustsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeTrustsError](src/AmazonDirectoryService/Errors/DescribeTrustsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUpdateDirectory(DescribeUpdateDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the updates of a directory for a particular update type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DescribeUpdateDirectory(new DescribeUpdateDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeUpdateDirectory.DirectoryService20150416DescribeUpdateDirectory,
    });
}
catch (ApiException<DescribeUpdateDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUpdateDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DescribeUpdateDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeUpdateDirectoryError](src/AmazonDirectoryService/Errors/DescribeUpdateDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableClientAuthentication(DisableClientAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables alternative client authentication methods for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DisableClientAuthentication(new DisableClientAuthenticationOperationRequest
    {
        XAmzTarget = XAmzTargetDisableClientAuthentication.DirectoryService20150416DisableClientAuthentication,
    });
}
catch (ApiException<DisableClientAuthenticationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableClientAuthenticationOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableClientAuthenticationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DisableClientAuthenticationError](src/AmazonDirectoryService/Errors/DisableClientAuthenticationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableLdaps(DisableLdapsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates LDAP secure calls for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DisableLdaps(new DisableLdapsOperationRequest
    {
        XAmzTarget = XAmzTargetDisableLdaps.DirectoryService20150416DisableLdaps,
    });
}
catch (ApiException<DisableLdapsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableLdapsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableLdapsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DisableLdapsError](src/AmazonDirectoryService/Errors/DisableLdapsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableRadius(DisableRadiusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables multi-factor authentication (MFA) with the Remote Authentication Dial In User Service (RADIUS) server for an AD Connector or Microsoft AD directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DisableRadius(new DisableRadiusOperationRequest
    {
        XAmzTarget = XAmzTargetDisableRadius.DirectoryService20150416DisableRadius,
    });
}
catch (ApiException<DisableRadiusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableRadiusOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableRadiusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DisableRadiusError](src/AmazonDirectoryService/Errors/DisableRadiusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableSso(DisableSsoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables single-sign on for a directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.DisableSso(new DisableSsoOperationRequest
    {
        XAmzTarget = XAmzTargetDisableSso.DirectoryService20150416DisableSso,
    });
}
catch (ApiException<DisableSsoError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableSsoOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/DisableSsoOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DisableSsoError](src/AmazonDirectoryService/Errors/DisableSsoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableClientAuthentication(EnableClientAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables alternative client authentication methods for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.EnableClientAuthentication(new EnableClientAuthenticationOperationRequest
    {
        XAmzTarget = XAmzTargetEnableClientAuthentication.DirectoryService20150416EnableClientAuthentication,
    });
}
catch (ApiException<EnableClientAuthenticationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableClientAuthenticationOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableClientAuthenticationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[EnableClientAuthenticationError](src/AmazonDirectoryService/Errors/EnableClientAuthenticationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableLdaps(EnableLdapsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates the switch for the specific directory to always use LDAP secure calls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.EnableLdaps(new EnableLdapsOperationRequest
    {
        XAmzTarget = XAmzTargetEnableLdaps.DirectoryService20150416EnableLdaps,
    });
}
catch (ApiException<EnableLdapsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableLdapsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableLdapsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[EnableLdapsError](src/AmazonDirectoryService/Errors/EnableLdapsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableRadius(EnableRadiusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables multi-factor authentication (MFA) with the Remote Authentication Dial In User Service (RADIUS) server for an AD Connector or Microsoft AD directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.EnableRadius(new EnableRadiusOperationRequest
    {
        XAmzTarget = XAmzTargetEnableRadius.DirectoryService20150416EnableRadius,
    });
}
catch (ApiException<EnableRadiusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableRadiusOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableRadiusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[EnableRadiusError](src/AmazonDirectoryService/Errors/EnableRadiusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableSso(EnableSsoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables single sign-on for a directory. Single sign-on allows users in your directory to access certain Amazon Web Services services from a computer joined to the directory without having to enter their credentials separately.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.EnableSso(new EnableSsoOperationRequest
    {
        XAmzTarget = XAmzTargetEnableSso.DirectoryService20150416EnableSso,
    });
}
catch (ApiException<EnableSsoError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableSsoOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/EnableSsoOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[EnableSsoError](src/AmazonDirectoryService/Errors/EnableSsoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDirectoryLimits(GetDirectoryLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains directory limit information for the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.GetDirectoryLimits(new GetDirectoryLimitsRequest
    {
        XAmzTarget = XAmzTargetGetDirectoryLimits.DirectoryService20150416GetDirectoryLimits,
    });
}
catch (ApiException<GetDirectoryLimitsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDirectoryLimitsRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/GetDirectoryLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[GetDirectoryLimitsError](src/AmazonDirectoryService/Errors/GetDirectoryLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSnapshotLimits(GetSnapshotLimitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains the manual snapshot limits for a directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.GetSnapshotLimits(new GetSnapshotLimitsOperationRequest
    {
        XAmzTarget = XAmzTargetGetSnapshotLimits.DirectoryService20150416GetSnapshotLimits,
    });
}
catch (ApiException<GetSnapshotLimitsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSnapshotLimitsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/GetSnapshotLimitsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[GetSnapshotLimitsError](src/AmazonDirectoryService/Errors/GetSnapshotLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCertificates(ListCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For the specified directory, lists all the certificates registered for a secure LDAP or client certificate authentication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ListCertificates(new ListCertificatesOperationRequest
    {
        XAmzTarget = XAmzTargetListCertificates.DirectoryService20150416ListCertificates,
    });
}
catch (ApiException<ListCertificatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCertificatesOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ListCertificatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListCertificatesError](src/AmazonDirectoryService/Errors/ListCertificatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIpRoutes(ListIpRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the address blocks that you have added to a directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ListIpRoutes(new ListIpRoutesOperationRequest
    {
        XAmzTarget = XAmzTargetListIpRoutes.DirectoryService20150416ListIpRoutes,
    });
}
catch (ApiException<ListIpRoutesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIpRoutesOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ListIpRoutesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListIpRoutesError](src/AmazonDirectoryService/Errors/ListIpRoutesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLogSubscriptions(ListLogSubscriptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the active log subscriptions for the Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ListLogSubscriptions(new ListLogSubscriptionsOperationRequest
    {
        XAmzTarget = XAmzTargetListLogSubscriptions.DirectoryService20150416ListLogSubscriptions,
    });
}
catch (ApiException<ListLogSubscriptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLogSubscriptionsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ListLogSubscriptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListLogSubscriptionsError](src/AmazonDirectoryService/Errors/ListLogSubscriptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSchemaExtensions(ListSchemaExtensionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all schema extensions applied to a Microsoft AD Directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ListSchemaExtensions(new ListSchemaExtensionsOperationRequest
    {
        XAmzTarget = XAmzTargetListSchemaExtensions.DirectoryService20150416ListSchemaExtensions,
    });
}
catch (ApiException<ListSchemaExtensionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSchemaExtensionsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ListSchemaExtensionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListSchemaExtensionsError](src/AmazonDirectoryService/Errors/ListSchemaExtensionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags on a directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.DirectoryService20150416ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDirectoryService/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterCertificate(RegisterCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a certificate for a secure LDAP or client certificate authentication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.RegisterCertificate(new RegisterCertificateOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterCertificate.DirectoryService20150416RegisterCertificate,
    });
}
catch (ApiException<RegisterCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCertificateOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/RegisterCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RegisterCertificateError](src/AmazonDirectoryService/Errors/RegisterCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterEventTopic(RegisterEventTopicOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a directory with an Amazon SNS topic. This establishes the directory as a publisher to the specified Amazon SNS topic. You can then receive email or text (SMS) messages when the status of your directory changes. You get notified if your directory goes from an Active status to an Impaired or Inoperable status. You also receive a notification when the directory returns to an Active status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.RegisterEventTopic(new RegisterEventTopicOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterEventTopic.DirectoryService20150416RegisterEventTopic,
    });
}
catch (ApiException<RegisterEventTopicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterEventTopicOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/RegisterEventTopicOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RegisterEventTopicError](src/AmazonDirectoryService/Errors/RegisterEventTopicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RejectSharedDirectory(RejectSharedDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects a directory sharing request that was sent from the directory owner account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.RejectSharedDirectory(new RejectSharedDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetRejectSharedDirectory.DirectoryService20150416RejectSharedDirectory,
    });
}
catch (ApiException<RejectSharedDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectSharedDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/RejectSharedDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RejectSharedDirectoryError](src/AmazonDirectoryService/Errors/RejectSharedDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveIpRoutes(RemoveIpRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes IP address blocks from a directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.RemoveIpRoutes(new RemoveIpRoutesOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveIpRoutes.DirectoryService20150416RemoveIpRoutes,
    });
}
catch (ApiException<RemoveIpRoutesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveIpRoutesOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/RemoveIpRoutesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RemoveIpRoutesError](src/AmazonDirectoryService/Errors/RemoveIpRoutesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveRegion(RemoveRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops all replication and removes the domain controllers from the specified Region. You cannot remove the primary Region with this operation. Instead, use the DeleteDirectory API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.RemoveRegion(new RemoveRegionOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveRegion.DirectoryService20150416RemoveRegion,
    });
}
catch (ApiException<RemoveRegionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveRegionOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/RemoveRegionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RemoveRegionError](src/AmazonDirectoryService/Errors/RemoveRegionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTagsFromResource(RemoveTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from a directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.RemoveTagsFromResource(new RemoveTagsFromResourceOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveTagsFromResource.DirectoryService20150416RemoveTagsFromResource,
    });
}
catch (ApiException<RemoveTagsFromResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsFromResourceOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/RemoveTagsFromResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsFromResourceError](src/AmazonDirectoryService/Errors/RemoveTagsFromResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResetUserPassword(ResetUserPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets the password for any user in your Managed Microsoft AD or Simple AD directory. Disabled users will become enabled and can be authenticated following the API call. You can reset the password for any user in your directory with the following exceptions: For Simple AD, you cannot reset the password for any user that is a member of either the Domain Admins or Enterprise Admins group except for the administrator user. For Managed Microsoft AD, you can only reset the password for a user that is in an OU based off of the NetBIOS name that you typed when you created your directory. For example, you cannot reset the password for a user in the Amazon Web Services Reserved OU. For more information about the OU structure for an Managed Microsoft AD directory, see What Gets Created in the Directory Service Administration Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ResetUserPassword(new ResetUserPasswordOperationRequest
    {
        XAmzTarget = XAmzTargetResetUserPassword.DirectoryService20150416ResetUserPassword,
    });
}
catch (ApiException<ResetUserPasswordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetUserPasswordOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ResetUserPasswordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ResetUserPasswordError](src/AmazonDirectoryService/Errors/ResetUserPasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreFromSnapshot(RestoreFromSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores a directory using an existing directory snapshot. When you restore a directory from a snapshot, any changes made to the directory after the snapshot date are overwritten. This action returns as soon as the restore operation is initiated. You can monitor the progress of the restore operation by calling the DescribeDirectories operation with the directory identifier. When the DirectoryDescription.Stage value changes to Active, the restore operation is complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.RestoreFromSnapshot(new RestoreFromSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetRestoreFromSnapshot.DirectoryService20150416RestoreFromSnapshot,
    });
}
catch (ApiException<RestoreFromSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreFromSnapshotOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/RestoreFromSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RestoreFromSnapshotError](src/AmazonDirectoryService/Errors/RestoreFromSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ShareDirectory(ShareDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shares a specified directory (DirectoryId) in your Amazon Web Services account (directory owner) with another Amazon Web Services account (directory consumer). With this operation you can use your directory from any Amazon Web Services account and from any Amazon VPC within an Amazon Web Services Region. When you share your Managed Microsoft AD directory, Directory Service creates a shared directory in the directory consumer account. This shared directory contains the metadata to provide access to the directory within the directory owner account. The shared directory is visible in all VPCs in the directory consumer account. The ShareMethod parameter determines whether the specified directory can be shared between Amazon Web Services accounts inside the same Amazon Web Services organization (ORGANIZATIONS). It also determines whether you can share the directory with any other Amazon Web Services account either inside or outside of the organization (HANDSHAKE). The ShareNotes parameter is only used when HANDSHAKE is called, which sends a directory sharing request to the directory consumer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.ShareDirectory(new ShareDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetShareDirectory.DirectoryService20150416ShareDirectory,
    });
}
catch (ApiException<ShareDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ShareDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/ShareDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ShareDirectoryError](src/AmazonDirectoryService/Errors/ShareDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartSchemaExtension(StartSchemaExtensionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a schema extension to a Microsoft AD directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.StartSchemaExtension(new StartSchemaExtensionOperationRequest
    {
        XAmzTarget = XAmzTargetStartSchemaExtension.DirectoryService20150416StartSchemaExtension,
    });
}
catch (ApiException<StartSchemaExtensionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSchemaExtensionOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/StartSchemaExtensionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[StartSchemaExtensionError](src/AmazonDirectoryService/Errors/StartSchemaExtensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnshareDirectory(UnshareDirectoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the directory sharing between the directory owner and consumer accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.UnshareDirectory(new UnshareDirectoryOperationRequest
    {
        XAmzTarget = XAmzTargetUnshareDirectory.DirectoryService20150416UnshareDirectory,
    });
}
catch (ApiException<UnshareDirectoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnshareDirectoryOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/UnshareDirectoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UnshareDirectoryError](src/AmazonDirectoryService/Errors/UnshareDirectoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateConditionalForwarder(UpdateConditionalForwarderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a conditional forwarder that has been set up for your Amazon Web Services directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.UpdateConditionalForwarder(new UpdateConditionalForwarderOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateConditionalForwarder.DirectoryService20150416UpdateConditionalForwarder,
    });
}
catch (ApiException<UpdateConditionalForwarderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConditionalForwarderOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateConditionalForwarderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateConditionalForwarderError](src/AmazonDirectoryService/Errors/UpdateConditionalForwarderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDirectorySetup(UpdateDirectorySetupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates directory configuration for the specified update type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.UpdateDirectorySetup(new UpdateDirectorySetupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDirectorySetup.DirectoryService20150416UpdateDirectorySetup,
    });
}
catch (ApiException<UpdateDirectorySetupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDirectorySetupOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateDirectorySetupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateDirectorySetupError](src/AmazonDirectoryService/Errors/UpdateDirectorySetupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateNumberOfDomainControllers(UpdateNumberOfDomainControllersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or removes domain controllers to or from the directory. Based on the difference between current value and new value (provided through this API call), domain controllers will be added or removed. It may take up to 45 minutes for any new domain controllers to become fully active once the requested number of domain controllers is updated. During this time, you cannot make another update request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.UpdateNumberOfDomainControllers(new UpdateNumberOfDomainControllersOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateNumberOfDomainControllers.DirectoryService20150416UpdateNumberOfDomainControllers,
    });
}
catch (ApiException<UpdateNumberOfDomainControllersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNumberOfDomainControllersOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateNumberOfDomainControllersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateNumberOfDomainControllersError](src/AmazonDirectoryService/Errors/UpdateNumberOfDomainControllersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRadius(UpdateRadiusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Remote Authentication Dial In User Service (RADIUS) server information for an AD Connector or Microsoft AD directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.UpdateRadius(new UpdateRadiusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateRadius.DirectoryService20150416UpdateRadius,
    });
}
catch (ApiException<UpdateRadiusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRadiusOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateRadiusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateRadiusError](src/AmazonDirectoryService/Errors/UpdateRadiusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSettings(UpdateSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configurable settings for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.UpdateSettings(new UpdateSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateSettings.DirectoryService20150416UpdateSettings,
    });
}
catch (ApiException<UpdateSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSettingsOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateSettingsError](src/AmazonDirectoryService/Errors/UpdateSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTrust(UpdateTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the trust that has been set up between your Managed Microsoft AD directory and an self-managed Active Directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.UpdateTrust(new UpdateTrustOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTrust.DirectoryService20150416UpdateTrust,
    });
}
catch (ApiException<UpdateTrustError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTrustOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/UpdateTrustOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateTrustError](src/AmazonDirectoryService/Errors/UpdateTrustError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task VerifyTrust(VerifyTrustOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Directory Service for Microsoft Active Directory allows you to configure and verify trust relationships. This action verifies a trust relationship between your Managed Microsoft AD directory and an external domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectoryService.VerifyTrust(new VerifyTrustOperationRequest
    {
        XAmzTarget = XAmzTargetVerifyTrust.DirectoryService20150416VerifyTrust,
    });
}
catch (ApiException<VerifyTrustError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyTrustOperationRequest](src/AmazonDirectoryService/Requests/AwsDirectoryService/VerifyTrustOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[VerifyTrustError](src/AmazonDirectoryService/Errors/VerifyTrustError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CaEnrollmentPolicy

> Source: [CaEnrollmentPolicy](src/AmazonDirectoryService/Api/CaEnrollmentPolicy.cs)

<details>
<summary><code>Task DescribeCaEnrollmentPolicy(DescribeCaEnrollmentPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about the certificate authority (CA) enrollment policy for the specified directory. This policy determines how client certificates are automatically enrolled and managed through Amazon Web Services Private Certificate Authority.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CaEnrollmentPolicy.DescribeCaEnrollmentPolicy(new DescribeCaEnrollmentPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi.DirectoryService20150416DescribeCaEnrollmentPolicy,
    });
}
catch (ApiException<DescribeCaEnrollmentPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCaEnrollmentPolicyOperationRequest](src/AmazonDirectoryService/Requests/CaEnrollmentPolicy/DescribeCaEnrollmentPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeCaEnrollmentPolicyError](src/AmazonDirectoryService/Errors/DescribeCaEnrollmentPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableCaEnrollmentPolicy(DisableCaEnrollmentPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the certificate authority (CA) enrollment policy for the specified directory. This stops automatic certificate enrollment and management for domain-joined clients, but does not affect existing certificates. Disabling the CA enrollment policy prevents new certificates from being automatically enrolled, but existing certificates remain valid and functional until they expire.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CaEnrollmentPolicy.DisableCaEnrollmentPolicy(new DisableCaEnrollmentPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetDisableCaEnrollmentPolicy.DirectoryService20150416DisableCaEnrollmentPolicy,
    });
}
catch (ApiException<DisableCaEnrollmentPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableCaEnrollmentPolicyOperationRequest](src/AmazonDirectoryService/Requests/CaEnrollmentPolicy/DisableCaEnrollmentPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DisableCaEnrollmentPolicyError](src/AmazonDirectoryService/Errors/DisableCaEnrollmentPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableCaEnrollmentPolicy(EnableCaEnrollmentPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables certificate authority (CA) enrollment policy for the specified directory. This allows domain-joined clients to automatically request and receive certificates from the specified Amazon Web Services Private Certificate Authority. Before enabling CA enrollment, ensure that the PCA connector is properly configured and accessible from the directory. The connector must be in an active state and have the necessary permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CaEnrollmentPolicy.EnableCaEnrollmentPolicy(new EnableCaEnrollmentPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetEnableCaEnrollmentPolicy.DirectoryService20150416EnableCaEnrollmentPolicy,
    });
}
catch (ApiException<EnableCaEnrollmentPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableCaEnrollmentPolicyOperationRequest](src/AmazonDirectoryService/Requests/CaEnrollmentPolicy/EnableCaEnrollmentPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[EnableCaEnrollmentPolicyError](src/AmazonDirectoryService/Errors/EnableCaEnrollmentPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DirectoryDataAccess

> Source: [DirectoryDataAccess](src/AmazonDirectoryService/Api/DirectoryDataAccess.cs)

<details>
<summary><code>Task DescribeDirectoryDataAccess(DescribeDirectoryDataAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains status of directory data access enablement through the Directory Service Data API for the specified directory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DirectoryDataAccess.DescribeDirectoryDataAccess(new DescribeDirectoryDataAccessOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi.DirectoryService20150416DescribeDirectoryDataAccess,
    });
}
catch (ApiException<DescribeDirectoryDataAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDirectoryDataAccessOperationRequest](src/AmazonDirectoryService/Requests/DirectoryDataAccess/DescribeDirectoryDataAccessOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeDirectoryDataAccessError](src/AmazonDirectoryService/Errors/DescribeDirectoryDataAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableDirectoryDataAccess(DisableDirectoryDataAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates access to directory data via the Directory Service Data API for the specified directory. For more information, see Directory Service Data API Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DirectoryDataAccess.DisableDirectoryDataAccess(new DisableDirectoryDataAccessOperationRequest
    {
        XAmzTarget = XAmzTargetDisableDirectoryDataAccess.DirectoryService20150416DisableDirectoryDataAccess,
    });
}
catch (ApiException<DisableDirectoryDataAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableDirectoryDataAccessOperationRequest](src/AmazonDirectoryService/Requests/DirectoryDataAccess/DisableDirectoryDataAccessOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DisableDirectoryDataAccessError](src/AmazonDirectoryService/Errors/DisableDirectoryDataAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableDirectoryDataAccess(EnableDirectoryDataAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables access to directory data via the Directory Service Data API for the specified directory. For more information, see Directory Service Data API Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DirectoryDataAccess.EnableDirectoryDataAccess(new EnableDirectoryDataAccessOperationRequest
    {
        XAmzTarget = XAmzTargetEnableDirectoryDataAccess.DirectoryService20150416EnableDirectoryDataAccess,
    });
}
catch (ApiException<EnableDirectoryDataAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableDirectoryDataAccessOperationRequest](src/AmazonDirectoryService/Requests/DirectoryDataAccess/EnableDirectoryDataAccessOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[EnableDirectoryDataAccessError](src/AmazonDirectoryService/Errors/EnableDirectoryDataAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groupmemberships

> Source: [Groupmemberships](src/AmazonDirectoryService/Api/Groupmemberships.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddGroupMember(AddGroupMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an existing user, group, or computer as a group member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groupmemberships.AddGroupMember(new AddGroupMemberRequest
    {
        DirectoryId = "some example string",
        Body = new GroupMembershipsAddGroupMemberRequest
        {
            GroupName = "Marketing",
            MemberName = "Pat Candella",
            MemberRealm = "europe.example.com",
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddGroupMemberError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddGroupMemberRequest](src/AmazonDirectoryService/Requests/Groupmemberships/AddGroupMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[AddGroupMemberError](src/AmazonDirectoryService/Errors/AddGroupMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupMembersResult&gt; ListGroupMembers(ListGroupMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns member information for the specified group. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the ListGroupMembers.NextToken member contains a token that you pass in the next call to ListGroupMembers. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groupmemberships.ListGroupMembers(new ListGroupMembersRequest
    {
        DirectoryId = "some example string",
        Body = new GroupMembershipsListGroupMembersRequest
        {
            Realm = "examplecorp.com",
            MemberRealm = "example.local",
            SamAccountName = "marketing",
        },
    });
    // TODO: Handle 'response' of type ListGroupMembersResult
}
catch (ApiException<ListGroupMembersError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupMembersRequest](src/AmazonDirectoryService/Requests/Groupmemberships/ListGroupMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupMembersResult](src/AmazonDirectoryService/Models/ListGroupMembersResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListGroupMembersError](src/AmazonDirectoryService/Errors/ListGroupMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupsForMemberResult&gt; ListGroupsForMember(ListGroupsForMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns group information for the specified member. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the ListGroupsForMember.NextToken member contains a token that you pass in the next call to ListGroupsForMember. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groupmemberships.ListGroupsForMember(new ListGroupsForMemberRequest
    {
        DirectoryId = "some example string",
        Body = new GroupMembershipsListGroupsForMemberRequest
        {
            Realm = "examplecorp.com",
            MemberRealm = "example.local",
            SamAccountName = "twhitlock",
        },
    });
    // TODO: Handle 'response' of type ListGroupsForMemberResult
}
catch (ApiException<ListGroupsForMemberError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsForMemberRequest](src/AmazonDirectoryService/Requests/Groupmemberships/ListGroupsForMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupsForMemberResult](src/AmazonDirectoryService/Models/ListGroupsForMemberResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListGroupsForMemberError](src/AmazonDirectoryService/Errors/ListGroupsForMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveGroupMember(RemoveGroupMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a member from a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groupmemberships.RemoveGroupMember(new RemoveGroupMemberRequest
    {
        DirectoryId = "some example string",
        Body = new GroupMembershipsRemoveGroupMemberRequest
        {
            GroupName = "DevOps",
            MemberName = "Pat Candella",
            MemberRealm = "example.local",
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveGroupMemberError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveGroupMemberRequest](src/AmazonDirectoryService/Requests/Groupmemberships/RemoveGroupMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RemoveGroupMemberError](src/AmazonDirectoryService/Errors/RemoveGroupMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groups

> Source: [Groups](src/AmazonDirectoryService/Api/Groups.cs)

<details>
<summary><code>Task&lt;CreateGroupResult&gt; CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.CreateGroup(new CreateGroupRequest
    {
        DirectoryId = "some example string",
        Body = new GroupsCreateGroupRequest
        {
            SamAccountName = "AcctngMail",
            GroupType = GroupType.Distribution,
            GroupScope = GroupScopeGroupsCreateGroupRequest.DomainLocal,
            OtherAttributes = new Dictionary<string, AttributeValue>
            {
                ["displayName"] = new AttributeValue { S = "Acctng-mailing-list" },
                ["description"] = new AttributeValue { S = "Accounting dept mailing list" },
            },
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type CreateGroupResult
}
catch (ApiException<CreateGroupError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupRequest](src/AmazonDirectoryService/Requests/Groups/CreateGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGroupResult](src/AmazonDirectoryService/Models/CreateGroupResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateGroupError](src/AmazonDirectoryService/Errors/CreateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteGroup(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.DeleteGroup(new DeleteGroupRequest
    {
        DirectoryId = "some example string",
        Body = new GroupsDeleteGroupRequest
        {
            SamAccountName = "marketing",
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteGroupError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupRequest](src/AmazonDirectoryService/Requests/Groups/DeleteGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupError](src/AmazonDirectoryService/Errors/DeleteGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeGroupResult&gt; DescribeGroup(DescribeGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specific group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.DescribeGroup(new DescribeGroupRequest
    {
        DirectoryId = "some example string",
        Body = new GroupsDescribeGroupRequest
        {
            Realm = "example.domain.com",
            SamAccountName = "DevOpsMail",
            OtherAttributes = ["displayName", "description", "objectGUID"],
        },
    });
    // TODO: Handle 'response' of type DescribeGroupResult
}
catch (ApiException<DescribeGroupError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGroupRequest](src/AmazonDirectoryService/Requests/Groups/DescribeGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeGroupResult](src/AmazonDirectoryService/Models/DescribeGroupResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeGroupError](src/AmazonDirectoryService/Errors/DescribeGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupsResult&gt; ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns group information for the specified directory. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the ListGroups.NextToken member contains a token that you pass in the next call to ListGroups. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.ListGroups(new ListGroupsRequest
    {
        DirectoryId = "some example string",
        Body = new GroupsListGroupsRequest { Realm = "examplecorp.com", NextToken = "123456", MaxResults = 123 },
    });
    // TODO: Handle 'response' of type ListGroupsResult
}
catch (ApiException<ListGroupsError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsRequest](src/AmazonDirectoryService/Requests/Groups/ListGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupsResult](src/AmazonDirectoryService/Models/ListGroupsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListGroupsError](src/AmazonDirectoryService/Errors/ListGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchGroupsResult&gt; SearchGroups(SearchGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches the specified directory for a group. You can find groups that match the SearchString parameter with the value of their attributes included in the SearchString parameter. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the SearchGroups.NextToken member contains a token that you pass in the next call to SearchGroups. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.SearchGroups(new SearchGroupsRequest
    {
        DirectoryId = "some example string",
        Body = new GroupsSearchGroupsRequest
        {
            SearchString = "Security",
            SearchAttributes = ["GroupScope"],
            Realm = "examplecorp.com",
            NextToken = "123456",
            MaxResults = 123,
        },
    });
    // TODO: Handle 'response' of type SearchGroupsResult
}
catch (ApiException<SearchGroupsError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchGroupsRequest](src/AmazonDirectoryService/Requests/Groups/SearchGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchGroupsResult](src/AmazonDirectoryService/Models/SearchGroupsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[SearchGroupsError](src/AmazonDirectoryService/Errors/SearchGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateGroup(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates group information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.UpdateGroup(new UpdateGroupRequest
    {
        DirectoryId = "some example string",
        Body = new GroupsUpdateGroupRequest
        {
            SamAccountName = "GuestsLocal",
            GroupType = GroupType.Security,
            GroupScope = GroupScope.Global,
            OtherAttributes = new Dictionary<string, AttributeValue>
            {
                ["preferredLanguage"] = new AttributeValue { S = "English" },
                ["co"] = new AttributeValue { S = "US" },
            },
            UpdateType = UpdateTypeAwsDirectoryServiceGroupsApi.Replace,
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateGroupError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupRequest](src/AmazonDirectoryService/Requests/Groups/UpdateGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupError](src/AmazonDirectoryService/Errors/UpdateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDirectoryService/Api/Operations.cs)

<details>
<summary><code>Task CreateHybridAd(CreateHybridAdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a hybrid directory that connects your self-managed Active Directory (AD) infrastructure and Amazon Web Services. You must have a successful directory assessment using StartADAssessment to validate your environment compatibility before you use this operation. Updates are applied asynchronously. Use DescribeDirectories to monitor the progress of directory creation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateHybridAd(new CreateHybridAdOperationRequest
    {
        XAmzTarget = XAmzTargetCreateHybridAd.DirectoryService20150416CreateHybridAd,
    });
}
catch (ApiException<CreateHybridAdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateHybridAdOperationRequest](src/AmazonDirectoryService/Requests/Operations/CreateHybridAdOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateHybridAdError](src/AmazonDirectoryService/Errors/CreateHybridAdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeHybridAdUpdate(DescribeHybridAdUpdateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about update activities for a hybrid directory. This operation provides details about configuration changes, administrator account updates, and self-managed instance settings (IDs and DNS IPs).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeHybridAdUpdate(new DescribeHybridAdUpdateOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeHybridAdUpdate.DirectoryService20150416DescribeHybridAdUpdate,
    });
}
catch (ApiException<DescribeHybridAdUpdateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeHybridAdUpdateOperationRequest](src/AmazonDirectoryService/Requests/Operations/DescribeHybridAdUpdateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeHybridAdUpdateError](src/AmazonDirectoryService/Errors/DescribeHybridAdUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreFromSnapshot2(RestoreFromSnapshot2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores a directory using an existing directory snapshot. When you restore a directory from a snapshot, any changes made to the directory after the snapshot date are overwritten. This action returns as soon as the restore operation is initiated. You can monitor the progress of the restore operation by calling the DescribeDirectories operation with the directory identifier. When the DirectoryDescription.Stage value changes to Active, the restore operation is complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RestoreFromSnapshot2(new RestoreFromSnapshot2Request
    {
        XAmzTarget = XAmzTargetRestoreFromSnapshot.DirectoryService20150416RestoreFromSnapshot,
    });
}
catch (ApiException<RestoreFromSnapshot2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreFromSnapshot2Request](src/AmazonDirectoryService/Requests/Operations/RestoreFromSnapshot2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[RestoreFromSnapshot2Error](src/AmazonDirectoryService/Errors/RestoreFromSnapshot2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ShareDirectory2(ShareDirectory2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shares a specified directory (DirectoryId) in your Amazon Web Services account (directory owner) with another Amazon Web Services account (directory consumer). With this operation you can use your directory from any Amazon Web Services account and from any Amazon VPC within an Amazon Web Services Region. When you share your Managed Microsoft AD directory, Directory Service creates a shared directory in the directory consumer account. This shared directory contains the metadata to provide access to the directory within the directory owner account. The shared directory is visible in all VPCs in the directory consumer account. The ShareMethod parameter determines whether the specified directory can be shared between Amazon Web Services accounts inside the same Amazon Web Services organization (ORGANIZATIONS). It also determines whether you can share the directory with any other Amazon Web Services account either inside or outside of the organization (HANDSHAKE). The ShareNotes parameter is only used when HANDSHAKE is called, which sends a directory sharing request to the directory consumer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ShareDirectory2(new ShareDirectory2Request
    {
        XAmzTarget = XAmzTargetShareDirectory.DirectoryService20150416ShareDirectory,
    });
}
catch (ApiException<ShareDirectory2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ShareDirectory2Request](src/AmazonDirectoryService/Requests/Operations/ShareDirectory2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ShareDirectory2Error](src/AmazonDirectoryService/Errors/ShareDirectory2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnshareDirectory2(UnshareDirectory2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the directory sharing between the directory owner and consumer accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UnshareDirectory2(new UnshareDirectory2Request
    {
        XAmzTarget = XAmzTargetUnshareDirectory.DirectoryService20150416UnshareDirectory,
    });
}
catch (ApiException<UnshareDirectory2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnshareDirectory2Request](src/AmazonDirectoryService/Requests/Operations/UnshareDirectory2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UnshareDirectory2Error](src/AmazonDirectoryService/Errors/UnshareDirectory2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateHybridAd(UpdateHybridAdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an existing hybrid directory. You can recover hybrid directory administrator account or modify self-managed instance settings. Updates are applied asynchronously. Use DescribeHybridADUpdate to monitor the progress of configuration changes. The InstanceIds must have a one-to-one correspondence with CustomerDnsIps, meaning that if the IP address for instance i-10243410 is 10.24.34.100 and the IP address for instance i-10243420 is 10.24.34.200, then the input arrays must maintain the same order relationship, either [10.24.34.100, 10.24.34.200] paired with [i-10243410, i-10243420] or [10.24.34.200, 10.24.34.100] paired with [i-10243420, i-10243410]. You must provide at least one update to UpdateHybridADRequest$HybridAdministratorAccountUpdate or UpdateHybridADRequest$SelfManagedInstancesSettings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateHybridAd(new UpdateHybridAdOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateHybridAd.DirectoryService20150416UpdateHybridAd,
    });
}
catch (ApiException<UpdateHybridAdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateHybridAdOperationRequest](src/AmazonDirectoryService/Requests/Operations/UpdateHybridAdOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateHybridAdError](src/AmazonDirectoryService/Errors/UpdateHybridAdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task VerifyTrust2(VerifyTrust2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Directory Service for Microsoft Active Directory allows you to configure and verify trust relationships. This action verifies a trust relationship between your Managed Microsoft AD directory and an external domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.VerifyTrust2(new VerifyTrust2Request
    {
        XAmzTarget = XAmzTargetVerifyTrust.DirectoryService20150416VerifyTrust,
    });
}
catch (ApiException<VerifyTrust2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyTrust2Request](src/AmazonDirectoryService/Requests/Operations/VerifyTrust2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[VerifyTrust2Error](src/AmazonDirectoryService/Errors/VerifyTrust2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Users

> Source: [Users](src/AmazonDirectoryService/Api/Users.cs)

<details>
<summary><code>Task&lt;CreateUserResult&gt; CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.CreateUser(new CreateUserRequest
    {
        DirectoryId = "some example string",
        Body = new UsersCreateUserRequest
        {
            SamAccountName = "pcandella",
            EmailAddress = "pcandella@exampledomain.com",
            GivenName = "Pat Candella",
            Surname = "Candella",
            OtherAttributes = new Dictionary<string, AttributeValue>
            {
                ["department"] = new AttributeValue { S = "HR" },
                ["homePhone"] = new AttributeValue { S = "212-555-0100" },
            },
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type CreateUserResult
}
catch (ApiException<CreateUserError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserRequest](src/AmazonDirectoryService/Requests/Users/CreateUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateUserResult](src/AmazonDirectoryService/Models/CreateUserResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[CreateUserError](src/AmazonDirectoryService/Errors/CreateUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.DeleteUser(new DeleteUserRequest
    {
        DirectoryId = "some example string",
        Body = new UsersDeleteUserRequest
        {
            SamAccountName = "pcandella",
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteUserError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserRequest](src/AmazonDirectoryService/Requests/Users/DeleteUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DeleteUserError](src/AmazonDirectoryService/Errors/DeleteUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeUserResult&gt; DescribeUser(DescribeUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specific user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.DescribeUser(new DescribeUserRequest
    {
        DirectoryId = "some example string",
        Body = new UsersDescribeUserRequest
        {
            SamAccountName = "twhitlock",
            OtherAttributes = ["department", "manager", "ipPhone", "pwdLastSet"],
            Realm = "examplecorp.com",
        },
    });
    // TODO: Handle 'response' of type DescribeUserResult
}
catch (ApiException<DescribeUserError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUserRequest](src/AmazonDirectoryService/Requests/Users/DescribeUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeUserResult](src/AmazonDirectoryService/Models/DescribeUserResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DescribeUserError](src/AmazonDirectoryService/Errors/DescribeUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisableUser(DisableUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates an active user account. For information about how to enable an inactive user account, see ResetUserPassword in the Directory Service API Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.DisableUser(new DisableUserRequest
    {
        DirectoryId = "some example string",
        Body = new UsersDisableUserRequest
        {
            SamAccountName = "twhitlock",
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisableUserError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableUserRequest](src/AmazonDirectoryService/Requests/Users/DisableUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[DisableUserError](src/AmazonDirectoryService/Errors/DisableUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListUsersResult&gt; ListUsers(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns user information for the specified directory. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the ListUsers.NextToken member contains a token that you pass in the next call to ListUsers. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.ListUsers(new ListUsersRequest
    {
        DirectoryId = "some example string",
        Body = new UsersListUsersRequest { Realm = "examplecorp.com" },
    });
    // TODO: Handle 'response' of type ListUsersResult
}
catch (ApiException<ListUsersError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUsersRequest](src/AmazonDirectoryService/Requests/Users/ListUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListUsersResult](src/AmazonDirectoryService/Models/ListUsersResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[ListUsersError](src/AmazonDirectoryService/Errors/ListUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchUsersResult&gt; SearchUsers(SearchUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches the specified directory for a user. You can find users that match the SearchString parameter with the value of their attributes included in the SearchString parameter. This operation supports pagination with the use of the NextToken request and response parameters. If more results are available, the SearchUsers.NextToken member contains a token that you pass in the next call to SearchUsers. This retrieves the next set of items. You can also specify a maximum number of return results with the MaxResults parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.SearchUsers(new SearchUsersRequest
    {
        DirectoryId = "some example string",
        Body = new UsersSearchUsersRequest
        {
            Realm = "examplecorp.com",
            SearchString = "DevOps",
            SearchAttributes = ["department"],
        },
    });
    // TODO: Handle 'response' of type SearchUsersResult
}
catch (ApiException<SearchUsersError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchUsersRequest](src/AmazonDirectoryService/Requests/Users/SearchUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchUsersResult](src/AmazonDirectoryService/Models/SearchUsersResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[SearchUsersError](src/AmazonDirectoryService/Errors/SearchUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateUser(UpdateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates user information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UpdateUser(new UpdateUserRequest
    {
        DirectoryId = "some example string",
        Body = new UsersUpdateUserRequest
        {
            SamAccountName = "twhitlock",
            EmailAddress = "twhitlock@examplecorp.com",
            GivenName = "Terry",
            Surname = "Whitlock",
            OtherAttributes = new Dictionary<string, AttributeValue>
            {
                ["telephoneNumber"] = new AttributeValue { S = "212-555-1111" },
                ["homePhone"] = new AttributeValue { S = "333-333-3333" },
                ["physicalDeliveryOfficeName"] = new AttributeValue { S = "Example Company" },
                ["streetAddress"] = new AttributeValue { S = "123 Any Street" },
                ["postalCode"] = new AttributeValue { S = "54321" },
                ["st"] = new AttributeValue { S = "WA" },
                ["co"] = new AttributeValue { S = "US" },
            },
            UpdateType = UpdateTypeAwsDirectoryServiceGroupsApi.Add,
            ClientToken = "550e8400-e29b-41d4-a716-446655440000",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateUserError> ex)
{
    if (ex.Error.TryGetDirectoryUnavailableException(out var error))
    {
        // TODO: Handle 'error' of type DirectoryUnavailableException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserRequest](src/AmazonDirectoryService/Requests/Users/UpdateUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDirectoryService/Core/Exceptions/ApiException.cs)&lt;[UpdateUserError](src/AmazonDirectoryService/Errors/UpdateUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

