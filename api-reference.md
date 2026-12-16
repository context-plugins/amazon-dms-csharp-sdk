# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDmsClient](src/AmazonDms/AmazonDmsClient.cs)

## AwsDatabaseMigrationService

> Source: [AwsDatabaseMigrationService](src/AmazonDms/Api/AwsDatabaseMigrationService.cs)

<details>
<summary><code>Task AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds metadata tags to an DMS resource, including replication instance, endpoint, subnet group, and migration task. These tags can also be used with cost allocation reporting to track cost associated with DMS resources, or used in a Condition statement in an IAM policy for DMS. For more information, see Tag data type description.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.AddTagsToResource(new AddTagsToResourceRequest
    {
        XAmzTarget = XAmzTarget.AmazonDmSv20160101AddTagsToResource,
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

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.AddTagsToResourceAsResult(new AddTagsToResourceRequest
{
    XAmzTarget = XAmzTarget.AmazonDmSv20160101AddTagsToResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsToResourceRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/AddTagsToResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[AddTagsToResourceError](src/AmazonDms/Errors/AddTagsToResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsToResourceError&gt;&gt; AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ApplyPendingMaintenanceAction(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a pending maintenance action to a resource (for example, to a replication instance).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ApplyPendingMaintenanceAction(new ApplyPendingMaintenanceActionRequest
    {
        XAmzTarget = XAmzTargetApplyPendingMaintenanceAction.AmazonDmSv20160101ApplyPendingMaintenanceAction,
    });
}
catch (ApiException<ApplyPendingMaintenanceActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ApplyPendingMaintenanceActionAsResult(
    new ApplyPendingMaintenanceActionRequest
    {
        XAmzTarget = XAmzTargetApplyPendingMaintenanceAction.AmazonDmSv20160101ApplyPendingMaintenanceAction,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApplyPendingMaintenanceActionRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ApplyPendingMaintenanceActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ApplyPendingMaintenanceActionError](src/AmazonDms/Errors/ApplyPendingMaintenanceActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ApplyPendingMaintenanceActionError&gt;&gt; ApplyPendingMaintenanceActionAsResult(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchStartRecommendations(BatchStartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Starts the analysis of up to 20 source databases to recommend target engines for each source database. This is a batch version of StartRecommendations. The result of analysis of each source database is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.BatchStartRecommendations(new BatchStartRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetBatchStartRecommendations.AmazonDmSv20160101BatchStartRecommendations,
    });
}
catch (ApiException<BatchStartRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.BatchStartRecommendationsAsResult(
    new BatchStartRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetBatchStartRecommendations.AmazonDmSv20160101BatchStartRecommendations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchStartRecommendationsOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/BatchStartRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[BatchStartRecommendationsError](src/AmazonDms/Errors/BatchStartRecommendationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchStartRecommendationsError&gt;&gt; BatchStartRecommendationsAsResult(BatchStartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CancelReplicationTaskAssessmentRun(CancelReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a single premigration assessment run. This operation prevents any individual assessments from running if they haven't started running. It also attempts to cancel any individual assessments that are currently running.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.CancelReplicationTaskAssessmentRun(
        new CancelReplicationTaskAssessmentRunRequest
        {
            XAmzTarget = XAmzTargetCancelReplicationTaskAssessmentRun.AmazonDmSv20160101CancelReplicationTaskAssessmentRun,
        });
}
catch (ApiException<CancelReplicationTaskAssessmentRunError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.CancelReplicationTaskAssessmentRunAsResult(
    new CancelReplicationTaskAssessmentRunRequest
    {
        XAmzTarget = XAmzTargetCancelReplicationTaskAssessmentRun.AmazonDmSv20160101CancelReplicationTaskAssessmentRun,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelReplicationTaskAssessmentRunRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/CancelReplicationTaskAssessmentRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CancelReplicationTaskAssessmentRunError](src/AmazonDms/Errors/CancelReplicationTaskAssessmentRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelReplicationTaskAssessmentRunError&gt;&gt; CancelReplicationTaskAssessmentRunAsResult(CancelReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateEndpoint(CreateEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an endpoint using the provided settings. For a MySQL source or target endpoint, don't explicitly specify the database using the DatabaseName request parameter on the CreateEndpoint API call. Specifying DatabaseName when you create a MySQL endpoint replicates all the task tables to this single database. For MySQL endpoints, you specify the database only when you specify the schema in the table-mapping rules of the DMS task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.CreateEndpoint(new CreateEndpointRequest
    {
        XAmzTarget = XAmzTargetCreateEndpoint.AmazonDmSv20160101CreateEndpoint,
    });
}
catch (ApiException<CreateEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.CreateEndpointAsResult(new CreateEndpointRequest
{
    XAmzTarget = XAmzTargetCreateEndpoint.AmazonDmSv20160101CreateEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEndpointRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateEndpointError](src/AmazonDms/Errors/CreateEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateEndpointError&gt;&gt; CreateEndpointAsResult(CreateEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateEventSubscription(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an DMS event notification subscription. You can specify the type of source (SourceType) you want to be notified of, provide a list of DMS source IDs (SourceIds) that triggers the events, and provide a list of event categories (EventCategories) for events you want to be notified of. If you specify both the SourceType and SourceIds, such as SourceType = replication-instance and SourceIdentifier = my-replinstance, you will be notified of all the replication instance events for the specified source. If you specify a SourceType but don't specify a SourceIdentifier, you receive notice of the events for that source type for all your DMS sources. If you don't specify either SourceType nor SourceIdentifier, you will be notified of events generated from all DMS sources belonging to your customer account. For more information about DMS events, see Working with Events and Notifications in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.CreateEventSubscription(new CreateEventSubscriptionRequest
    {
        XAmzTarget = XAmzTargetCreateEventSubscription.AmazonDmSv20160101CreateEventSubscription,
    });
}
catch (ApiException<CreateEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.CreateEventSubscriptionAsResult(new CreateEventSubscriptionRequest
{
    XAmzTarget = XAmzTargetCreateEventSubscription.AmazonDmSv20160101CreateEventSubscription,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventSubscriptionRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateEventSubscriptionError](src/AmazonDms/Errors/CreateEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateEventSubscriptionError&gt;&gt; CreateEventSubscriptionAsResult(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateFleetAdvisorCollector(CreateFleetAdvisorCollectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Creates a Fleet Advisor collector using the specified parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.CreateFleetAdvisorCollector(new CreateFleetAdvisorCollectorOperationRequest
    {
        XAmzTarget = XAmzTargetCreateFleetAdvisorCollector.AmazonDmSv20160101CreateFleetAdvisorCollector,
    });
}
catch (ApiException<CreateFleetAdvisorCollectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.CreateFleetAdvisorCollectorAsResult(
    new CreateFleetAdvisorCollectorOperationRequest
    {
        XAmzTarget = XAmzTargetCreateFleetAdvisorCollector.AmazonDmSv20160101CreateFleetAdvisorCollector,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFleetAdvisorCollectorOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateFleetAdvisorCollectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateFleetAdvisorCollectorError](src/AmazonDms/Errors/CreateFleetAdvisorCollectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateFleetAdvisorCollectorError&gt;&gt; CreateFleetAdvisorCollectorAsResult(CreateFleetAdvisorCollectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateReplicationInstance(CreateReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the replication instance using the specified parameters. DMS requires that your account have certain roles with appropriate permissions before you can create a replication instance. For information on the required roles, see Creating the IAM Roles to Use With the CLI and DMS API. For information on the required permissions, see IAM Permissions Needed to Use DMS. If you don't specify a version when creating a replication instance, DMS will create the instance using the default engine version. For information about the default engine version, see Release Notes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.CreateReplicationInstance(new CreateReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetCreateReplicationInstance.AmazonDmSv20160101CreateReplicationInstance,
    });
}
catch (ApiException<CreateReplicationInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.CreateReplicationInstanceAsResult(
    new CreateReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetCreateReplicationInstance.AmazonDmSv20160101CreateReplicationInstance,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationInstanceRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateReplicationInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationInstanceError](src/AmazonDms/Errors/CreateReplicationInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateReplicationInstanceError&gt;&gt; CreateReplicationInstanceAsResult(CreateReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateReplicationSubnetGroup(CreateReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a replication subnet group given a list of the subnet IDs in a VPC. The VPC needs to have at least one subnet in at least two availability zones in the Amazon Web Services Region, otherwise the service will throw a ReplicationSubnetGroupDoesNotCoverEnoughAZs exception. If a replication subnet group exists in your Amazon Web Services account, the CreateReplicationSubnetGroup action returns the following error message: The Replication Subnet Group already exists. In this case, delete the existing replication subnet group. To do so, use the DeleteReplicationSubnetGroup action. Optionally, choose Subnet groups in the DMS console, then choose your subnet group. Next, choose Delete from Actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.CreateReplicationSubnetGroup(new CreateReplicationSubnetGroupRequest
    {
        XAmzTarget = XAmzTargetCreateReplicationSubnetGroup.AmazonDmSv20160101CreateReplicationSubnetGroup,
    });
}
catch (ApiException<CreateReplicationSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.CreateReplicationSubnetGroupAsResult(
    new CreateReplicationSubnetGroupRequest
    {
        XAmzTarget = XAmzTargetCreateReplicationSubnetGroup.AmazonDmSv20160101CreateReplicationSubnetGroup,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationSubnetGroupRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateReplicationSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationSubnetGroupError](src/AmazonDms/Errors/CreateReplicationSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateReplicationSubnetGroupError&gt;&gt; CreateReplicationSubnetGroupAsResult(CreateReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateReplicationTask(CreateReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a replication task using the specified parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.CreateReplicationTask(new CreateReplicationTaskRequest
    {
        XAmzTarget = XAmzTargetCreateReplicationTask.AmazonDmSv20160101CreateReplicationTask,
    });
}
catch (ApiException<CreateReplicationTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.CreateReplicationTaskAsResult(new CreateReplicationTaskRequest
{
    XAmzTarget = XAmzTargetCreateReplicationTask.AmazonDmSv20160101CreateReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationTaskRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateReplicationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationTaskError](src/AmazonDms/Errors/CreateReplicationTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateReplicationTaskError&gt;&gt; CreateReplicationTaskAsResult(CreateReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCertificate(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified certificate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteCertificate(new DeleteCertificateRequest
    {
        XAmzTarget = XAmzTargetDeleteCertificate.AmazonDmSv20160101DeleteCertificate,
    });
}
catch (ApiException<DeleteCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteCertificateAsResult(new DeleteCertificateRequest
{
    XAmzTarget = XAmzTargetDeleteCertificate.AmazonDmSv20160101DeleteCertificate,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCertificateRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteCertificateError](src/AmazonDms/Errors/DeleteCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCertificateError&gt;&gt; DeleteCertificateAsResult(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the connection between a replication instance and an endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteConnection(new DeleteConnectionRequest
    {
        XAmzTarget = XAmzTargetDeleteConnection.AmazonDmSv20160101DeleteConnection,
    });
}
catch (ApiException<DeleteConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteConnectionAsResult(new DeleteConnectionRequest
{
    XAmzTarget = XAmzTargetDeleteConnection.AmazonDmSv20160101DeleteConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectionRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectionError](src/AmazonDms/Errors/DeleteConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteConnectionError&gt;&gt; DeleteConnectionAsResult(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEndpoint(DeleteEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified endpoint. All tasks associated with the endpoint must be deleted before you can delete the endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteEndpoint(new DeleteEndpointRequest
    {
        XAmzTarget = XAmzTargetDeleteEndpoint.AmazonDmSv20160101DeleteEndpoint,
    });
}
catch (ApiException<DeleteEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteEndpointAsResult(new DeleteEndpointRequest
{
    XAmzTarget = XAmzTargetDeleteEndpoint.AmazonDmSv20160101DeleteEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEndpointRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteEndpointError](src/AmazonDms/Errors/DeleteEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteEndpointError&gt;&gt; DeleteEndpointAsResult(DeleteEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEventSubscription(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an DMS event subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteEventSubscription(new DeleteEventSubscriptionRequest
    {
        XAmzTarget = XAmzTargetDeleteEventSubscription.AmazonDmSv20160101DeleteEventSubscription,
    });
}
catch (ApiException<DeleteEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteEventSubscriptionAsResult(new DeleteEventSubscriptionRequest
{
    XAmzTarget = XAmzTargetDeleteEventSubscription.AmazonDmSv20160101DeleteEventSubscription,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventSubscriptionRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteEventSubscriptionError](src/AmazonDms/Errors/DeleteEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteEventSubscriptionError&gt;&gt; DeleteEventSubscriptionAsResult(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteFleetAdvisorCollector(DeleteFleetAdvisorCollectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Deletes the specified Fleet Advisor collector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteFleetAdvisorCollector(new DeleteFleetAdvisorCollectorRequest
    {
        XAmzTarget = XAmzTargetDeleteFleetAdvisorCollector.AmazonDmSv20160101DeleteFleetAdvisorCollector,
    });
}
catch (ApiException<DeleteFleetAdvisorCollectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteFleetAdvisorCollectorAsResult(
    new DeleteFleetAdvisorCollectorRequest
    {
        XAmzTarget = XAmzTargetDeleteFleetAdvisorCollector.AmazonDmSv20160101DeleteFleetAdvisorCollector,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetAdvisorCollectorRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteFleetAdvisorCollectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetAdvisorCollectorError](src/AmazonDms/Errors/DeleteFleetAdvisorCollectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteFleetAdvisorCollectorError&gt;&gt; DeleteFleetAdvisorCollectorAsResult(DeleteFleetAdvisorCollectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteFleetAdvisorDatabases(DeleteFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Deletes the specified Fleet Advisor collector databases.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteFleetAdvisorDatabases(new DeleteFleetAdvisorDatabasesOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteFleetAdvisorDatabases.AmazonDmSv20160101DeleteFleetAdvisorDatabases,
    });
}
catch (ApiException<DeleteFleetAdvisorDatabasesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteFleetAdvisorDatabasesAsResult(
    new DeleteFleetAdvisorDatabasesOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteFleetAdvisorDatabases.AmazonDmSv20160101DeleteFleetAdvisorDatabases,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetAdvisorDatabasesOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteFleetAdvisorDatabasesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetAdvisorDatabasesError](src/AmazonDms/Errors/DeleteFleetAdvisorDatabasesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteFleetAdvisorDatabasesError&gt;&gt; DeleteFleetAdvisorDatabasesAsResult(DeleteFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationInstance(DeleteReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified replication instance. You must delete any migration tasks that are associated with the replication instance before you can delete it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteReplicationInstance(new DeleteReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetDeleteReplicationInstance.AmazonDmSv20160101DeleteReplicationInstance,
    });
}
catch (ApiException<DeleteReplicationInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteReplicationInstanceAsResult(
    new DeleteReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetDeleteReplicationInstance.AmazonDmSv20160101DeleteReplicationInstance,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationInstanceRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationInstanceError](src/AmazonDms/Errors/DeleteReplicationInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationInstanceError&gt;&gt; DeleteReplicationInstanceAsResult(DeleteReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationSubnetGroup(DeleteReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a subnet group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteReplicationSubnetGroup(new DeleteReplicationSubnetGroupRequest
    {
        XAmzTarget = XAmzTargetDeleteReplicationSubnetGroup.AmazonDmSv20160101DeleteReplicationSubnetGroup,
    });
}
catch (ApiException<DeleteReplicationSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteReplicationSubnetGroupAsResult(
    new DeleteReplicationSubnetGroupRequest
    {
        XAmzTarget = XAmzTargetDeleteReplicationSubnetGroup.AmazonDmSv20160101DeleteReplicationSubnetGroup,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationSubnetGroupRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationSubnetGroupError](src/AmazonDms/Errors/DeleteReplicationSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationSubnetGroupError&gt;&gt; DeleteReplicationSubnetGroupAsResult(DeleteReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationTask(DeleteReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified replication task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteReplicationTask(new DeleteReplicationTaskRequest
    {
        XAmzTarget = XAmzTargetDeleteReplicationTask.AmazonDmSv20160101DeleteReplicationTask,
    });
}
catch (ApiException<DeleteReplicationTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteReplicationTaskAsResult(new DeleteReplicationTaskRequest
{
    XAmzTarget = XAmzTargetDeleteReplicationTask.AmazonDmSv20160101DeleteReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationTaskRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationTaskError](src/AmazonDms/Errors/DeleteReplicationTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationTaskError&gt;&gt; DeleteReplicationTaskAsResult(DeleteReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationTaskAssessmentRun(DeleteReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the record of a single premigration assessment run. This operation removes all metadata that DMS maintains about this assessment run. However, the operation leaves untouched all information about this assessment run that is stored in your Amazon S3 bucket.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DeleteReplicationTaskAssessmentRun(
        new DeleteReplicationTaskAssessmentRunRequest
        {
            XAmzTarget = XAmzTargetDeleteReplicationTaskAssessmentRun.AmazonDmSv20160101DeleteReplicationTaskAssessmentRun,
        });
}
catch (ApiException<DeleteReplicationTaskAssessmentRunError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DeleteReplicationTaskAssessmentRunAsResult(
    new DeleteReplicationTaskAssessmentRunRequest
    {
        XAmzTarget = XAmzTargetDeleteReplicationTaskAssessmentRun.AmazonDmSv20160101DeleteReplicationTaskAssessmentRun,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationTaskAssessmentRunRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationTaskAssessmentRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationTaskAssessmentRunError](src/AmazonDms/Errors/DeleteReplicationTaskAssessmentRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationTaskAssessmentRunError&gt;&gt; DeleteReplicationTaskAssessmentRunAsResult(DeleteReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccountAttributes(DescribeAccountAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the DMS attributes for a customer account. These attributes include DMS quotas for the account and a unique account identifier in a particular DMS region. DMS quotas include a list of resource quotas supported by the account, such as the number of replication instances allowed. The description for each resource quota, includes the quota name, current usage toward that quota, and the quota's maximum value. DMS uses the unique account identifier to name each artifact used by DMS in the given region. This command does not take any parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeAccountAttributes(new DescribeAccountAttributesRequest
    {
        XAmzTarget = XAmzTargetDescribeAccountAttributes.AmazonDmSv20160101DescribeAccountAttributes,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeAccountAttributesAsResult(
    new DescribeAccountAttributesRequest
    {
        XAmzTarget = XAmzTargetDescribeAccountAttributes.AmazonDmSv20160101DescribeAccountAttributes,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountAttributesRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeAccountAttributesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeAccountAttributesAsResult(DescribeAccountAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplicableIndividualAssessments(DescribeApplicableIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a list of individual assessments that you can specify for a new premigration assessment run, given one or more parameters. If you specify an existing migration task, this operation provides the default individual assessments you can specify for that task. Otherwise, the specified parameters model elements of a possible migration task on which to base a premigration assessment run. To use these migration task modeling parameters, you must specify an existing replication instance, a source database engine, a target database engine, and a migration type. This combination of parameters potentially limits the default individual assessments available for an assessment run created for a corresponding migration task. If you specify no parameters, this operation provides a list of all possible individual assessments that you can specify for an assessment run. If you specify any one of the task modeling parameters, you must specify all of them or the operation cannot provide a list of individual assessments. The only parameter that you can specify alone is for an existing migration task. The specified task definition then determines the default list of individual assessments that yo

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeApplicableIndividualAssessments(
        new DescribeApplicableIndividualAssessmentsRequest
        {
            XAmzTarget = XAmzTargetDescribeApplicableIndividualAssessments.AmazonDmSv20160101DescribeApplicableIndividualAssessments,
        });
}
catch (ApiException<DescribeApplicableIndividualAssessmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeApplicableIndividualAssessmentsAsResult(
    new DescribeApplicableIndividualAssessmentsRequest
    {
        XAmzTarget = XAmzTargetDescribeApplicableIndividualAssessments.AmazonDmSv20160101DescribeApplicableIndividualAssessments,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicableIndividualAssessmentsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeApplicableIndividualAssessmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicableIndividualAssessmentsError](src/AmazonDms/Errors/DescribeApplicableIndividualAssessmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeApplicableIndividualAssessmentsError&gt;&gt; DescribeApplicableIndividualAssessmentsAsResult(DescribeApplicableIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCertificates(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a description of the certificate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeCertificates(new DescribeCertificatesRequest
    {
        XAmzTarget = XAmzTargetDescribeCertificates.AmazonDmSv20160101DescribeCertificates,
    });
}
catch (ApiException<DescribeCertificatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeCertificatesAsResult(new DescribeCertificatesRequest
{
    XAmzTarget = XAmzTargetDescribeCertificates.AmazonDmSv20160101DescribeCertificates,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCertificatesRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeCertificatesError](src/AmazonDms/Errors/DescribeCertificatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCertificatesError&gt;&gt; DescribeCertificatesAsResult(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeConnections(DescribeConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the status of the connections that have been made between the replication instance and an endpoint. Connections are created when you test an endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeConnections(new DescribeConnectionsRequest
    {
        XAmzTarget = XAmzTargetDescribeConnections.AmazonDmSv20160101DescribeConnections,
    });
}
catch (ApiException<DescribeConnectionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeConnectionsAsResult(new DescribeConnectionsRequest
{
    XAmzTarget = XAmzTargetDescribeConnections.AmazonDmSv20160101DescribeConnections,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectionsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectionsError](src/AmazonDms/Errors/DescribeConnectionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeConnectionsError&gt;&gt; DescribeConnectionsAsResult(DescribeConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEndpointSettings(DescribeEndpointSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the possible endpoint settings available when you create an endpoint for a specific database engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeEndpointSettings(new DescribeEndpointSettingsRequest
    {
        XAmzTarget = XAmzTargetDescribeEndpointSettings.AmazonDmSv20160101DescribeEndpointSettings,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeEndpointSettingsAsResult(
    new DescribeEndpointSettingsRequest
    {
        XAmzTarget = XAmzTargetDescribeEndpointSettings.AmazonDmSv20160101DescribeEndpointSettings,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointSettingsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEndpointSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEndpointSettingsAsResult(DescribeEndpointSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEndpointTypes(DescribeEndpointTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the type of endpoints available.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeEndpointTypes(new DescribeEndpointTypesRequest
    {
        XAmzTarget = XAmzTargetDescribeEndpointTypes.AmazonDmSv20160101DescribeEndpointTypes,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeEndpointTypesAsResult(new DescribeEndpointTypesRequest
{
    XAmzTarget = XAmzTargetDescribeEndpointTypes.AmazonDmSv20160101DescribeEndpointTypes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointTypesRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEndpointTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEndpointTypesAsResult(DescribeEndpointTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEndpoints(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the endpoints for your account in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeEndpoints(new DescribeEndpointsRequest
    {
        XAmzTarget = XAmzTargetDescribeEndpoints.AmazonDmSv20160101DescribeEndpoints,
    });
}
catch (ApiException<DescribeEndpointsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeEndpointsAsResult(new DescribeEndpointsRequest
{
    XAmzTarget = XAmzTargetDescribeEndpoints.AmazonDmSv20160101DescribeEndpoints,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeEndpointsError](src/AmazonDms/Errors/DescribeEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEndpointsError&gt;&gt; DescribeEndpointsAsResult(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventCategories(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists categories for all event source types, or, if specified, for a specified source type. You can see a list of the event categories and source types in Working with Events and Notifications in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeEventCategories(new DescribeEventCategoriesRequest
    {
        XAmzTarget = XAmzTargetDescribeEventCategories.AmazonDmSv20160101DescribeEventCategories,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeEventCategoriesAsResult(new DescribeEventCategoriesRequest
{
    XAmzTarget = XAmzTargetDescribeEventCategories.AmazonDmSv20160101DescribeEventCategories,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventCategoriesRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEventCategoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEventCategoriesAsResult(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventSubscriptions(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the event subscriptions for a customer account. The description of a subscription includes SubscriptionName, SNSTopicARN, CustomerID, SourceType, SourceID, CreationTime, and Status. If you specify SubscriptionName, this action lists the description for that subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeEventSubscriptions(new DescribeEventSubscriptionsRequest
    {
        XAmzTarget = XAmzTargetDescribeEventSubscriptions.AmazonDmSv20160101DescribeEventSubscriptions,
    });
}
catch (ApiException<DescribeEventSubscriptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeEventSubscriptionsAsResult(
    new DescribeEventSubscriptionsRequest
    {
        XAmzTarget = XAmzTargetDescribeEventSubscriptions.AmazonDmSv20160101DescribeEventSubscriptions,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventSubscriptionsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEventSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeEventSubscriptionsError](src/AmazonDms/Errors/DescribeEventSubscriptionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventSubscriptionsError&gt;&gt; DescribeEventSubscriptionsAsResult(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists events for a given source identifier and source type. You can also specify a start and end time. For more information on DMS events, see Working with Events and Notifications in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeEvents(new DescribeEventsRequest
    {
        XAmzTarget = XAmzTargetDescribeEvents.AmazonDmSv20160101DescribeEvents,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeEventsAsResult(new DescribeEventsRequest
{
    XAmzTarget = XAmzTargetDescribeEvents.AmazonDmSv20160101DescribeEvents,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEventsAsResult(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetAdvisorCollectors(DescribeFleetAdvisorCollectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Returns a list of the Fleet Advisor collectors in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeFleetAdvisorCollectors(
        new DescribeFleetAdvisorCollectorsOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeFleetAdvisorCollectors.AmazonDmSv20160101DescribeFleetAdvisorCollectors,
        });
}
catch (ApiException<DescribeFleetAdvisorCollectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeFleetAdvisorCollectorsAsResult(
    new DescribeFleetAdvisorCollectorsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetAdvisorCollectors.AmazonDmSv20160101DescribeFleetAdvisorCollectors,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetAdvisorCollectorsOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorCollectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetAdvisorCollectorsError](src/AmazonDms/Errors/DescribeFleetAdvisorCollectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeFleetAdvisorCollectorsError&gt;&gt; DescribeFleetAdvisorCollectorsAsResult(DescribeFleetAdvisorCollectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetAdvisorDatabases(DescribeFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Returns a list of Fleet Advisor databases in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeFleetAdvisorDatabases(
        new DescribeFleetAdvisorDatabasesOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeFleetAdvisorDatabases.AmazonDmSv20160101DescribeFleetAdvisorDatabases,
        });
}
catch (ApiException<DescribeFleetAdvisorDatabasesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeFleetAdvisorDatabasesAsResult(
    new DescribeFleetAdvisorDatabasesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetAdvisorDatabases.AmazonDmSv20160101DescribeFleetAdvisorDatabases,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetAdvisorDatabasesOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorDatabasesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetAdvisorDatabasesError](src/AmazonDms/Errors/DescribeFleetAdvisorDatabasesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeFleetAdvisorDatabasesError&gt;&gt; DescribeFleetAdvisorDatabasesAsResult(DescribeFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetAdvisorLsaAnalysis(DescribeFleetAdvisorLsaAnalysisOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Provides descriptions of large-scale assessment (LSA) analyses produced by your Fleet Advisor collectors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeFleetAdvisorLsaAnalysis(
        new DescribeFleetAdvisorLsaAnalysisOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeFleetAdvisorLsaAnalysis.AmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis,
        });
}
catch (ApiException<DescribeFleetAdvisorLsaAnalysisError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeFleetAdvisorLsaAnalysisAsResult(
    new DescribeFleetAdvisorLsaAnalysisOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetAdvisorLsaAnalysis.AmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetAdvisorLsaAnalysisOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorLsaAnalysisOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetAdvisorLsaAnalysisError](src/AmazonDms/Errors/DescribeFleetAdvisorLsaAnalysisError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeFleetAdvisorLsaAnalysisError&gt;&gt; DescribeFleetAdvisorLsaAnalysisAsResult(DescribeFleetAdvisorLsaAnalysisOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetAdvisorSchemaObjectSummary(DescribeFleetAdvisorSchemaObjectSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Provides descriptions of the schemas discovered by your Fleet Advisor collectors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeFleetAdvisorSchemaObjectSummary(
        new DescribeFleetAdvisorSchemaObjectSummaryOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeFleetAdvisorSchemaObjectSummary.AmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary,
        });
}
catch (ApiException<DescribeFleetAdvisorSchemaObjectSummaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeFleetAdvisorSchemaObjectSummaryAsResult(
    new DescribeFleetAdvisorSchemaObjectSummaryOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetAdvisorSchemaObjectSummary.AmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetAdvisorSchemaObjectSummaryOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorSchemaObjectSummaryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetAdvisorSchemaObjectSummaryError](src/AmazonDms/Errors/DescribeFleetAdvisorSchemaObjectSummaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeFleetAdvisorSchemaObjectSummaryError&gt;&gt; DescribeFleetAdvisorSchemaObjectSummaryAsResult(DescribeFleetAdvisorSchemaObjectSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetAdvisorSchemas(DescribeFleetAdvisorSchemasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Returns a list of schemas detected by Fleet Advisor Collectors in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeFleetAdvisorSchemas(new DescribeFleetAdvisorSchemasOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetAdvisorSchemas.AmazonDmSv20160101DescribeFleetAdvisorSchemas,
    });
}
catch (ApiException<DescribeFleetAdvisorSchemasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeFleetAdvisorSchemasAsResult(
    new DescribeFleetAdvisorSchemasOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetAdvisorSchemas.AmazonDmSv20160101DescribeFleetAdvisorSchemas,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetAdvisorSchemasOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorSchemasOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetAdvisorSchemasError](src/AmazonDms/Errors/DescribeFleetAdvisorSchemasError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeFleetAdvisorSchemasError&gt;&gt; DescribeFleetAdvisorSchemasAsResult(DescribeFleetAdvisorSchemasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeOrderableReplicationInstances(DescribeOrderableReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the replication instance types that can be created in the specified region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeOrderableReplicationInstances(
        new DescribeOrderableReplicationInstancesRequest
        {
            XAmzTarget = XAmzTargetDescribeOrderableReplicationInstances.AmazonDmSv20160101DescribeOrderableReplicationInstances,
        });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeOrderableReplicationInstancesAsResult(
    new DescribeOrderableReplicationInstancesRequest
    {
        XAmzTarget = XAmzTargetDescribeOrderableReplicationInstances.AmazonDmSv20160101DescribeOrderableReplicationInstances,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOrderableReplicationInstancesRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeOrderableReplicationInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeOrderableReplicationInstancesAsResult(DescribeOrderableReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePendingMaintenanceActions(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of upcoming maintenance events for replication instances in your account in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribePendingMaintenanceActions(
        new DescribePendingMaintenanceActionsRequest
        {
            XAmzTarget = XAmzTargetDescribePendingMaintenanceActions.AmazonDmSv20160101DescribePendingMaintenanceActions,
        });
}
catch (ApiException<DescribePendingMaintenanceActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribePendingMaintenanceActionsAsResult(
    new DescribePendingMaintenanceActionsRequest
    {
        XAmzTarget = XAmzTargetDescribePendingMaintenanceActions.AmazonDmSv20160101DescribePendingMaintenanceActions,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePendingMaintenanceActionsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribePendingMaintenanceActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribePendingMaintenanceActionsError](src/AmazonDms/Errors/DescribePendingMaintenanceActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribePendingMaintenanceActionsError&gt;&gt; DescribePendingMaintenanceActionsAsResult(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRecommendationLimitations(DescribeRecommendationLimitationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Returns a paginated list of limitations for recommendations of target Amazon Web Services engines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeRecommendationLimitations(
        new DescribeRecommendationLimitationsOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeRecommendationLimitations.AmazonDmSv20160101DescribeRecommendationLimitations,
        });
}
catch (ApiException<DescribeRecommendationLimitationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeRecommendationLimitationsAsResult(
    new DescribeRecommendationLimitationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRecommendationLimitations.AmazonDmSv20160101DescribeRecommendationLimitations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRecommendationLimitationsOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeRecommendationLimitationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeRecommendationLimitationsError](src/AmazonDms/Errors/DescribeRecommendationLimitationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeRecommendationLimitationsError&gt;&gt; DescribeRecommendationLimitationsAsResult(DescribeRecommendationLimitationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRecommendations(DescribeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Returns a paginated list of target engine recommendations for your source databases.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeRecommendations(new DescribeRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRecommendations.AmazonDmSv20160101DescribeRecommendations,
    });
}
catch (ApiException<DescribeRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeRecommendationsAsResult(
    new DescribeRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRecommendations.AmazonDmSv20160101DescribeRecommendations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRecommendationsOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeRecommendationsError](src/AmazonDms/Errors/DescribeRecommendationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeRecommendationsError&gt;&gt; DescribeRecommendationsAsResult(DescribeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRefreshSchemasStatus(DescribeRefreshSchemasStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status of the RefreshSchemas operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeRefreshSchemasStatus(new DescribeRefreshSchemasStatusRequest
    {
        XAmzTarget = XAmzTargetDescribeRefreshSchemasStatus.AmazonDmSv20160101DescribeRefreshSchemasStatus,
    });
}
catch (ApiException<DescribeRefreshSchemasStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeRefreshSchemasStatusAsResult(
    new DescribeRefreshSchemasStatusRequest
    {
        XAmzTarget = XAmzTargetDescribeRefreshSchemasStatus.AmazonDmSv20160101DescribeRefreshSchemasStatus,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRefreshSchemasStatusRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeRefreshSchemasStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeRefreshSchemasStatusError](src/AmazonDms/Errors/DescribeRefreshSchemasStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeRefreshSchemasStatusError&gt;&gt; DescribeRefreshSchemasStatusAsResult(DescribeRefreshSchemasStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationInstanceTaskLogs(DescribeReplicationInstanceTaskLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the task logs for the specified task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeReplicationInstanceTaskLogs(
        new DescribeReplicationInstanceTaskLogsRequest
        {
            XAmzTarget = XAmzTargetDescribeReplicationInstanceTaskLogs.AmazonDmSv20160101DescribeReplicationInstanceTaskLogs,
        });
}
catch (ApiException<DescribeReplicationInstanceTaskLogsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeReplicationInstanceTaskLogsAsResult(
    new DescribeReplicationInstanceTaskLogsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationInstanceTaskLogs.AmazonDmSv20160101DescribeReplicationInstanceTaskLogs,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationInstanceTaskLogsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationInstanceTaskLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationInstanceTaskLogsError](src/AmazonDms/Errors/DescribeReplicationInstanceTaskLogsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationInstanceTaskLogsError&gt;&gt; DescribeReplicationInstanceTaskLogsAsResult(DescribeReplicationInstanceTaskLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationInstances(DescribeReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about replication instances for your account in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeReplicationInstances(new DescribeReplicationInstancesRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationInstances.AmazonDmSv20160101DescribeReplicationInstances,
    });
}
catch (ApiException<DescribeReplicationInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeReplicationInstancesAsResult(
    new DescribeReplicationInstancesRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationInstances.AmazonDmSv20160101DescribeReplicationInstances,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationInstancesRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationInstancesError](src/AmazonDms/Errors/DescribeReplicationInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationInstancesError&gt;&gt; DescribeReplicationInstancesAsResult(DescribeReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationSubnetGroups(DescribeReplicationSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the replication subnet groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeReplicationSubnetGroups(new DescribeReplicationSubnetGroupsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationSubnetGroups.AmazonDmSv20160101DescribeReplicationSubnetGroups,
    });
}
catch (ApiException<DescribeReplicationSubnetGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeReplicationSubnetGroupsAsResult(
    new DescribeReplicationSubnetGroupsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationSubnetGroups.AmazonDmSv20160101DescribeReplicationSubnetGroups,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationSubnetGroupsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationSubnetGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationSubnetGroupsError](src/AmazonDms/Errors/DescribeReplicationSubnetGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationSubnetGroupsError&gt;&gt; DescribeReplicationSubnetGroupsAsResult(DescribeReplicationSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationTaskAssessmentResults(DescribeReplicationTaskAssessmentResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the task assessment results from the Amazon S3 bucket that DMS creates in your Amazon Web Services account. This action always returns the latest results. For more information about DMS task assessments, see Creating a task assessment report in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeReplicationTaskAssessmentResults(
        new DescribeReplicationTaskAssessmentResultsRequest
        {
            XAmzTarget = XAmzTargetDescribeReplicationTaskAssessmentResults.AmazonDmSv20160101DescribeReplicationTaskAssessmentResults,
        });
}
catch (ApiException<DescribeReplicationTaskAssessmentResultsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeReplicationTaskAssessmentResultsAsResult(
    new DescribeReplicationTaskAssessmentResultsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationTaskAssessmentResults.AmazonDmSv20160101DescribeReplicationTaskAssessmentResults,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationTaskAssessmentResultsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTaskAssessmentResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationTaskAssessmentResultsError](src/AmazonDms/Errors/DescribeReplicationTaskAssessmentResultsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationTaskAssessmentResultsError&gt;&gt; DescribeReplicationTaskAssessmentResultsAsResult(DescribeReplicationTaskAssessmentResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationTaskAssessmentRuns(DescribeReplicationTaskAssessmentRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of premigration assessment runs based on filter settings. These filter settings can specify a combination of premigration assessment runs, migration tasks, replication instances, and assessment run status values. This operation doesn't return information about individual assessments. For this information, see the DescribeReplicationTaskIndividualAssessments operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeReplicationTaskAssessmentRuns(
        new DescribeReplicationTaskAssessmentRunsRequest
        {
            XAmzTarget = XAmzTargetDescribeReplicationTaskAssessmentRuns.AmazonDmSv20160101DescribeReplicationTaskAssessmentRuns,
        });
}
catch (ApiException<DescribeReplicationTaskAssessmentRunsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeReplicationTaskAssessmentRunsAsResult(
    new DescribeReplicationTaskAssessmentRunsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationTaskAssessmentRuns.AmazonDmSv20160101DescribeReplicationTaskAssessmentRuns,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationTaskAssessmentRunsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTaskAssessmentRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationTaskAssessmentRunsError](src/AmazonDms/Errors/DescribeReplicationTaskAssessmentRunsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationTaskAssessmentRunsError&gt;&gt; DescribeReplicationTaskAssessmentRunsAsResult(DescribeReplicationTaskAssessmentRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationTaskIndividualAssessments(DescribeReplicationTaskIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of individual assessments based on filter settings. These filter settings can specify a combination of premigration assessment runs, migration tasks, and assessment status values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeReplicationTaskIndividualAssessments(
        new DescribeReplicationTaskIndividualAssessmentsRequest
        {
            XAmzTarget = XAmzTargetDescribeReplicationTaskIndividualAssessments.AmazonDmSv20160101DescribeReplicationTaskIndividualAssessments,
        });
}
catch (ApiException<DescribeReplicationTaskIndividualAssessmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeReplicationTaskIndividualAssessmentsAsResult(
    new DescribeReplicationTaskIndividualAssessmentsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationTaskIndividualAssessments.AmazonDmSv20160101DescribeReplicationTaskIndividualAssessments,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationTaskIndividualAssessmentsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTaskIndividualAssessmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationTaskIndividualAssessmentsError](src/AmazonDms/Errors/DescribeReplicationTaskIndividualAssessmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationTaskIndividualAssessmentsError&gt;&gt; DescribeReplicationTaskIndividualAssessmentsAsResult(DescribeReplicationTaskIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationTasks(DescribeReplicationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about replication tasks for your account in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeReplicationTasks(new DescribeReplicationTasksRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationTasks.AmazonDmSv20160101DescribeReplicationTasks,
    });
}
catch (ApiException<DescribeReplicationTasksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeReplicationTasksAsResult(
    new DescribeReplicationTasksRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationTasks.AmazonDmSv20160101DescribeReplicationTasks,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationTasksRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationTasksError](src/AmazonDms/Errors/DescribeReplicationTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationTasksError&gt;&gt; DescribeReplicationTasksAsResult(DescribeReplicationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSchemas(DescribeSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the schema for the specified endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeSchemas(new DescribeSchemasRequest
    {
        XAmzTarget = XAmzTargetDescribeSchemas.AmazonDmSv20160101DescribeSchemas,
    });
}
catch (ApiException<DescribeSchemasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeSchemasAsResult(new DescribeSchemasRequest
{
    XAmzTarget = XAmzTargetDescribeSchemas.AmazonDmSv20160101DescribeSchemas,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSchemasRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeSchemasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeSchemasError](src/AmazonDms/Errors/DescribeSchemasError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeSchemasError&gt;&gt; DescribeSchemasAsResult(DescribeSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTableStatistics(DescribeTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns table statistics on the database migration task, including table name, rows inserted, rows updated, and rows deleted. Note that the "last updated" column the DMS console only indicates the time that DMS last updated the table statistics record for a table. It does not indicate the time of the last update to the table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.DescribeTableStatistics(new DescribeTableStatisticsRequest
    {
        XAmzTarget = XAmzTargetDescribeTableStatistics.AmazonDmSv20160101DescribeTableStatistics,
    });
}
catch (ApiException<DescribeTableStatisticsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.DescribeTableStatisticsAsResult(new DescribeTableStatisticsRequest
{
    XAmzTarget = XAmzTargetDescribeTableStatistics.AmazonDmSv20160101DescribeTableStatistics,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTableStatisticsRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeTableStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeTableStatisticsError](src/AmazonDms/Errors/DescribeTableStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTableStatisticsError&gt;&gt; DescribeTableStatisticsAsResult(DescribeTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportCertificate(ImportCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads the specified certificate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ImportCertificate(new ImportCertificateRequest
    {
        XAmzTarget = XAmzTargetImportCertificate.AmazonDmSv20160101ImportCertificate,
    });
}
catch (ApiException<ImportCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ImportCertificateAsResult(new ImportCertificateRequest
{
    XAmzTarget = XAmzTargetImportCertificate.AmazonDmSv20160101ImportCertificate,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportCertificateRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ImportCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ImportCertificateError](src/AmazonDms/Errors/ImportCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ImportCertificateError&gt;&gt; ImportCertificateAsResult(ImportCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all metadata tags attached to an DMS resource, including replication instance, endpoint, subnet group, and migration task. For more information, see Tag data type description.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ListTagsForResource(new ListTagsForResourceRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.AmazonDmSv20160101ListTagsForResource,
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

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.AmazonDmSv20160101ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDms/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyEndpoint(ModifyEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified endpoint. For a MySQL source or target endpoint, don't explicitly specify the database using the DatabaseName request parameter on the ModifyEndpoint API call. Specifying DatabaseName when you modify a MySQL endpoint replicates all the task tables to this single database. For MySQL endpoints, you specify the database only when you specify the schema in the table-mapping rules of the DMS task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ModifyEndpoint(new ModifyEndpointRequest
    {
        XAmzTarget = XAmzTargetModifyEndpoint.AmazonDmSv20160101ModifyEndpoint,
    });
}
catch (ApiException<ModifyEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ModifyEndpointAsResult(new ModifyEndpointRequest
{
    XAmzTarget = XAmzTargetModifyEndpoint.AmazonDmSv20160101ModifyEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyEndpointRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyEndpointError](src/AmazonDms/Errors/ModifyEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyEndpointError&gt;&gt; ModifyEndpointAsResult(ModifyEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyEventSubscription(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing DMS event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ModifyEventSubscription(new ModifyEventSubscriptionRequest
    {
        XAmzTarget = XAmzTargetModifyEventSubscription.AmazonDmSv20160101ModifyEventSubscription,
    });
}
catch (ApiException<ModifyEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ModifyEventSubscriptionAsResult(new ModifyEventSubscriptionRequest
{
    XAmzTarget = XAmzTargetModifyEventSubscription.AmazonDmSv20160101ModifyEventSubscription,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyEventSubscriptionRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyEventSubscriptionError](src/AmazonDms/Errors/ModifyEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyEventSubscriptionError&gt;&gt; ModifyEventSubscriptionAsResult(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationInstance(ModifyReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the replication instance to apply new settings. You can change one or more parameters by specifying these parameters and the new values in the request. Some settings are applied during the maintenance window.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ModifyReplicationInstance(new ModifyReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetModifyReplicationInstance.AmazonDmSv20160101ModifyReplicationInstance,
    });
}
catch (ApiException<ModifyReplicationInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ModifyReplicationInstanceAsResult(
    new ModifyReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetModifyReplicationInstance.AmazonDmSv20160101ModifyReplicationInstance,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationInstanceRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyReplicationInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationInstanceError](src/AmazonDms/Errors/ModifyReplicationInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationInstanceError&gt;&gt; ModifyReplicationInstanceAsResult(ModifyReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationSubnetGroup(ModifyReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the settings for the specified replication subnet group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ModifyReplicationSubnetGroup(new ModifyReplicationSubnetGroupRequest
    {
        XAmzTarget = XAmzTargetModifyReplicationSubnetGroup.AmazonDmSv20160101ModifyReplicationSubnetGroup,
    });
}
catch (ApiException<ModifyReplicationSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ModifyReplicationSubnetGroupAsResult(
    new ModifyReplicationSubnetGroupRequest
    {
        XAmzTarget = XAmzTargetModifyReplicationSubnetGroup.AmazonDmSv20160101ModifyReplicationSubnetGroup,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationSubnetGroupRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyReplicationSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationSubnetGroupError](src/AmazonDms/Errors/ModifyReplicationSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationSubnetGroupError&gt;&gt; ModifyReplicationSubnetGroupAsResult(ModifyReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationTask(ModifyReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified replication task. You can't modify the task endpoints. The task must be stopped before you can modify it. For more information about DMS tasks, see Working with Migration Tasks in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ModifyReplicationTask(new ModifyReplicationTaskRequest
    {
        XAmzTarget = XAmzTargetModifyReplicationTask.AmazonDmSv20160101ModifyReplicationTask,
    });
}
catch (ApiException<ModifyReplicationTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ModifyReplicationTaskAsResult(new ModifyReplicationTaskRequest
{
    XAmzTarget = XAmzTargetModifyReplicationTask.AmazonDmSv20160101ModifyReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationTaskRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyReplicationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationTaskError](src/AmazonDms/Errors/ModifyReplicationTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationTaskError&gt;&gt; ModifyReplicationTaskAsResult(ModifyReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MoveReplicationTask(MoveReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Moves a replication task from its current replication instance to a different target replication instance using the specified parameters. The target replication instance must be created with the same or later DMS version as the current replication instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.MoveReplicationTask(new MoveReplicationTaskRequest
    {
        XAmzTarget = XAmzTargetMoveReplicationTask.AmazonDmSv20160101MoveReplicationTask,
    });
}
catch (ApiException<MoveReplicationTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.MoveReplicationTaskAsResult(new MoveReplicationTaskRequest
{
    XAmzTarget = XAmzTargetMoveReplicationTask.AmazonDmSv20160101MoveReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MoveReplicationTaskRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/MoveReplicationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[MoveReplicationTaskError](src/AmazonDms/Errors/MoveReplicationTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MoveReplicationTaskError&gt;&gt; MoveReplicationTaskAsResult(MoveReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebootReplicationInstance(RebootReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reboots a replication instance. Rebooting results in a momentary outage, until the replication instance becomes available again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.RebootReplicationInstance(new RebootReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetRebootReplicationInstance.AmazonDmSv20160101RebootReplicationInstance,
    });
}
catch (ApiException<RebootReplicationInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.RebootReplicationInstanceAsResult(
    new RebootReplicationInstanceRequest
    {
        XAmzTarget = XAmzTargetRebootReplicationInstance.AmazonDmSv20160101RebootReplicationInstance,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootReplicationInstanceRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/RebootReplicationInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RebootReplicationInstanceError](src/AmazonDms/Errors/RebootReplicationInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RebootReplicationInstanceError&gt;&gt; RebootReplicationInstanceAsResult(RebootReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RefreshSchemas(RefreshSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Populates the schema for the specified endpoint. This is an asynchronous operation and can take several minutes. You can check the status of this operation by calling the DescribeRefreshSchemasStatus operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.RefreshSchemas(new RefreshSchemasRequest
    {
        XAmzTarget = XAmzTargetRefreshSchemas.AmazonDmSv20160101RefreshSchemas,
    });
}
catch (ApiException<RefreshSchemasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.RefreshSchemasAsResult(new RefreshSchemasRequest
{
    XAmzTarget = XAmzTargetRefreshSchemas.AmazonDmSv20160101RefreshSchemas,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RefreshSchemasRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/RefreshSchemasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RefreshSchemasError](src/AmazonDms/Errors/RefreshSchemasError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RefreshSchemasError&gt;&gt; RefreshSchemasAsResult(RefreshSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ReloadTables(ReloadTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reloads the target database table with the source data. You can only use this operation with a task in the RUNNING state, otherwise the service will throw an InvalidResourceStateFault exception.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.ReloadTables(new ReloadTablesRequest
    {
        XAmzTarget = XAmzTargetReloadTables.AmazonDmSv20160101ReloadTables,
    });
}
catch (ApiException<ReloadTablesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.ReloadTablesAsResult(new ReloadTablesRequest
{
    XAmzTarget = XAmzTargetReloadTables.AmazonDmSv20160101ReloadTables,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReloadTablesRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/ReloadTablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ReloadTablesError](src/AmazonDms/Errors/ReloadTablesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ReloadTablesError&gt;&gt; ReloadTablesAsResult(ReloadTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes metadata tags from an DMS resource, including replication instance, endpoint, subnet group, and migration task. For more information, see Tag data type description.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.RemoveTagsFromResource(new RemoveTagsFromResourceRequest
    {
        XAmzTarget = XAmzTargetRemoveTagsFromResource.AmazonDmSv20160101RemoveTagsFromResource,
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

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.RemoveTagsFromResourceAsResult(new RemoveTagsFromResourceRequest
{
    XAmzTarget = XAmzTargetRemoveTagsFromResource.AmazonDmSv20160101RemoveTagsFromResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsFromResourceRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/RemoveTagsFromResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsFromResourceError](src/AmazonDms/Errors/RemoveTagsFromResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsFromResourceError&gt;&gt; RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RunFleetAdvisorLsaAnalysis(RunFleetAdvisorLsaAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Runs large-scale assessment (LSA) analysis on every Fleet Advisor collector in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.RunFleetAdvisorLsaAnalysis(new RunFleetAdvisorLsaAnalysisRequest
    {
        XAmzTarget = XAmzTargetRunFleetAdvisorLsaAnalysis.AmazonDmSv20160101RunFleetAdvisorLsaAnalysis,
    });
}
catch (ApiException<RunFleetAdvisorLsaAnalysisError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.RunFleetAdvisorLsaAnalysisAsResult(
    new RunFleetAdvisorLsaAnalysisRequest
    {
        XAmzTarget = XAmzTargetRunFleetAdvisorLsaAnalysis.AmazonDmSv20160101RunFleetAdvisorLsaAnalysis,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RunFleetAdvisorLsaAnalysisRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/RunFleetAdvisorLsaAnalysisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RunFleetAdvisorLsaAnalysisError](src/AmazonDms/Errors/RunFleetAdvisorLsaAnalysisError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RunFleetAdvisorLsaAnalysisError&gt;&gt; RunFleetAdvisorLsaAnalysisAsResult(RunFleetAdvisorLsaAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartRecommendations(StartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

End of support notice: On May 20, 2026, Amazon Web Services will end support for Amazon Web Services DMS Fleet Advisor;. After May 20, 2026, you will no longer be able to access the Amazon Web Services DMS Fleet Advisor; console or Amazon Web Services DMS Fleet Advisor; resources. For more information, see Amazon Web Services DMS Fleet Advisor end of support. Starts the analysis of your source database to provide recommendations of target engines. You can create recommendations for multiple source databases using BatchStartRecommendations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.StartRecommendations(new StartRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetStartRecommendations.AmazonDmSv20160101StartRecommendations,
    });
}
catch (ApiException<StartRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.StartRecommendationsAsResult(
    new StartRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetStartRecommendations.AmazonDmSv20160101StartRecommendations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartRecommendationsOperationRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/StartRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartRecommendationsError](src/AmazonDms/Errors/StartRecommendationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartRecommendationsError&gt;&gt; StartRecommendationsAsResult(StartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartReplicationTask(StartReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the replication task. For more information about DMS tasks, see Working with Migration Tasks in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.StartReplicationTask(new StartReplicationTaskRequest
    {
        XAmzTarget = XAmzTargetStartReplicationTask.AmazonDmSv20160101StartReplicationTask,
    });
}
catch (ApiException<StartReplicationTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.StartReplicationTaskAsResult(new StartReplicationTaskRequest
{
    XAmzTarget = XAmzTargetStartReplicationTask.AmazonDmSv20160101StartReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReplicationTaskRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/StartReplicationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartReplicationTaskError](src/AmazonDms/Errors/StartReplicationTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartReplicationTaskError&gt;&gt; StartReplicationTaskAsResult(StartReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartReplicationTaskAssessment(StartReplicationTaskAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the replication task assessment for unsupported data types in the source database. You can only use this operation for a task if the following conditions are true: The task must be in the stopped state. The task must have successful connections to the source and target. If either of these conditions are not met, an InvalidResourceStateFault error will result. For information about DMS task assessments, see Creating a task assessment report in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.StartReplicationTaskAssessment(new StartReplicationTaskAssessmentRequest
    {
        XAmzTarget = XAmzTargetStartReplicationTaskAssessment.AmazonDmSv20160101StartReplicationTaskAssessment,
    });
}
catch (ApiException<StartReplicationTaskAssessmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.StartReplicationTaskAssessmentAsResult(
    new StartReplicationTaskAssessmentRequest
    {
        XAmzTarget = XAmzTargetStartReplicationTaskAssessment.AmazonDmSv20160101StartReplicationTaskAssessment,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReplicationTaskAssessmentRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/StartReplicationTaskAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartReplicationTaskAssessmentError](src/AmazonDms/Errors/StartReplicationTaskAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartReplicationTaskAssessmentError&gt;&gt; StartReplicationTaskAssessmentAsResult(StartReplicationTaskAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartReplicationTaskAssessmentRun(StartReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a new premigration assessment run for one or more individual assessments of a migration task. The assessments that you can specify depend on the source and target database engine and the migration type defined for the given task. To run this operation, your migration task must already be created. After you run this operation, you can review the status of each individual assessment. You can also run the migration task manually after the assessment run and its individual assessments complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.StartReplicationTaskAssessmentRun(
        new StartReplicationTaskAssessmentRunRequest
        {
            XAmzTarget = XAmzTargetStartReplicationTaskAssessmentRun.AmazonDmSv20160101StartReplicationTaskAssessmentRun,
        });
}
catch (ApiException<StartReplicationTaskAssessmentRunError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.StartReplicationTaskAssessmentRunAsResult(
    new StartReplicationTaskAssessmentRunRequest
    {
        XAmzTarget = XAmzTargetStartReplicationTaskAssessmentRun.AmazonDmSv20160101StartReplicationTaskAssessmentRun,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReplicationTaskAssessmentRunRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/StartReplicationTaskAssessmentRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartReplicationTaskAssessmentRunError](src/AmazonDms/Errors/StartReplicationTaskAssessmentRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartReplicationTaskAssessmentRunError&gt;&gt; StartReplicationTaskAssessmentRunAsResult(StartReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopReplicationTask(StopReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the replication task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.StopReplicationTask(new StopReplicationTaskRequest
    {
        XAmzTarget = XAmzTargetStopReplicationTask.AmazonDmSv20160101StopReplicationTask,
    });
}
catch (ApiException<StopReplicationTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.StopReplicationTaskAsResult(new StopReplicationTaskRequest
{
    XAmzTarget = XAmzTargetStopReplicationTask.AmazonDmSv20160101StopReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopReplicationTaskRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/StopReplicationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StopReplicationTaskError](src/AmazonDms/Errors/StopReplicationTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopReplicationTaskError&gt;&gt; StopReplicationTaskAsResult(StopReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestConnection(TestConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests the connection between the replication instance and the endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.TestConnection(new TestConnectionRequest
    {
        XAmzTarget = XAmzTargetTestConnection.AmazonDmSv20160101TestConnection,
    });
}
catch (ApiException<TestConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.TestConnectionAsResult(new TestConnectionRequest
{
    XAmzTarget = XAmzTargetTestConnection.AmazonDmSv20160101TestConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestConnectionRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/TestConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[TestConnectionError](src/AmazonDms/Errors/TestConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TestConnectionError&gt;&gt; TestConnectionAsResult(TestConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSubscriptionsToEventBridge(UpdateSubscriptionsToEventBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Migrates 10 active and enabled Amazon SNS subscriptions at a time and converts them to corresponding Amazon EventBridge rules. By default, this operation migrates subscriptions only when all your replication instance versions are 3.4.5 or higher. If any replication instances are from versions earlier than 3.4.5, the operation raises an error and tells you to upgrade these instances to version 3.4.5 or higher. To enable migration regardless of version, set the Force option to true. However, if you don't upgrade instances earlier than version 3.4.5, some types of events might not be available when you use Amazon EventBridge. To call this operation, make sure that you have certain permissions added to your user account. For more information, see Migrating event subscriptions to Amazon EventBridge in the Amazon Web Services Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDatabaseMigrationService.UpdateSubscriptionsToEventBridge(
        new UpdateSubscriptionsToEventBridgeRequest
        {
            XAmzTarget = XAmzTargetUpdateSubscriptionsToEventBridge.AmazonDmSv20160101UpdateSubscriptionsToEventBridge,
        });
}
catch (ApiException<UpdateSubscriptionsToEventBridgeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDatabaseMigrationService.UpdateSubscriptionsToEventBridgeAsResult(
    new UpdateSubscriptionsToEventBridgeRequest
    {
        XAmzTarget = XAmzTargetUpdateSubscriptionsToEventBridge.AmazonDmSv20160101UpdateSubscriptionsToEventBridge,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubscriptionsToEventBridgeRequest](src/AmazonDms/Requests/AwsDatabaseMigrationService/UpdateSubscriptionsToEventBridgeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[UpdateSubscriptionsToEventBridgeError](src/AmazonDms/Errors/UpdateSubscriptionsToEventBridgeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateSubscriptionsToEventBridgeError&gt;&gt; UpdateSubscriptionsToEventBridgeAsResult(UpdateSubscriptionsToEventBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataMigrationApi

> Source: [DataMigrationApi](src/AmazonDms/Api/DataMigrationApi.cs)

<details>
<summary><code>Task CreateDataMigration(CreateDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data migration using the provided settings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataMigrationApi.CreateDataMigration(new CreateDataMigrationRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi.AmazonDmSv20160101CreateDataMigration,
    });
}
catch (ApiException<CreateDataMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataMigrationApi.CreateDataMigrationAsResult(new CreateDataMigrationRequest
{
    XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi.AmazonDmSv20160101CreateDataMigration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataMigrationRequest](src/AmazonDms/Requests/DataMigrationApi/CreateDataMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateDataMigrationError](src/AmazonDms/Errors/CreateDataMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDataMigrationError&gt;&gt; CreateDataMigrationAsResult(CreateDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDataMigration(DeleteDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified data migration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataMigrationApi.DeleteDataMigration(new DeleteDataMigrationRequest
    {
        XAmzTarget = XAmzTargetDeleteDataMigration.AmazonDmSv20160101DeleteDataMigration,
    });
}
catch (ApiException<DeleteDataMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataMigrationApi.DeleteDataMigrationAsResult(new DeleteDataMigrationRequest
{
    XAmzTarget = XAmzTargetDeleteDataMigration.AmazonDmSv20160101DeleteDataMigration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataMigrationRequest](src/AmazonDms/Requests/DataMigrationApi/DeleteDataMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteDataMigrationError](src/AmazonDms/Errors/DeleteDataMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDataMigrationError&gt;&gt; DeleteDataMigrationAsResult(DeleteDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDataMigrations(DescribeDataMigrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about data migrations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataMigrationApi.DescribeDataMigrations(new DescribeDataMigrationsRequest
    {
        XAmzTarget = XAmzTargetDescribeDataMigrations.AmazonDmSv20160101DescribeDataMigrations,
    });
}
catch (ApiException<DescribeDataMigrationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataMigrationApi.DescribeDataMigrationsAsResult(new DescribeDataMigrationsRequest
{
    XAmzTarget = XAmzTargetDescribeDataMigrations.AmazonDmSv20160101DescribeDataMigrations,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDataMigrationsRequest](src/AmazonDms/Requests/DataMigrationApi/DescribeDataMigrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeDataMigrationsError](src/AmazonDms/Errors/DescribeDataMigrationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDataMigrationsError&gt;&gt; DescribeDataMigrationsAsResult(DescribeDataMigrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDataMigration(ModifyDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing DMS data migration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataMigrationApi.ModifyDataMigration(new ModifyDataMigrationRequest
    {
        XAmzTarget = XAmzTargetModifyDataMigration.AmazonDmSv20160101ModifyDataMigration,
    });
}
catch (ApiException<ModifyDataMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataMigrationApi.ModifyDataMigrationAsResult(new ModifyDataMigrationRequest
{
    XAmzTarget = XAmzTargetModifyDataMigration.AmazonDmSv20160101ModifyDataMigration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDataMigrationRequest](src/AmazonDms/Requests/DataMigrationApi/ModifyDataMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyDataMigrationError](src/AmazonDms/Errors/ModifyDataMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDataMigrationError&gt;&gt; ModifyDataMigrationAsResult(ModifyDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartDataMigration(StartDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the specified data migration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataMigrationApi.StartDataMigration(new StartDataMigrationRequest
    {
        XAmzTarget = XAmzTargetStartDataMigration.AmazonDmSv20160101StartDataMigration,
    });
}
catch (ApiException<StartDataMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataMigrationApi.StartDataMigrationAsResult(new StartDataMigrationRequest
{
    XAmzTarget = XAmzTargetStartDataMigration.AmazonDmSv20160101StartDataMigration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDataMigrationRequest](src/AmazonDms/Requests/DataMigrationApi/StartDataMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartDataMigrationError](src/AmazonDms/Errors/StartDataMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartDataMigrationError&gt;&gt; StartDataMigrationAsResult(StartDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopDataMigration(StopDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the specified data migration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataMigrationApi.StopDataMigration(new StopDataMigrationRequest
    {
        XAmzTarget = XAmzTargetStopDataMigration.AmazonDmSv20160101StopDataMigration,
    });
}
catch (ApiException<StopDataMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataMigrationApi.StopDataMigrationAsResult(new StopDataMigrationRequest
{
    XAmzTarget = XAmzTargetStopDataMigration.AmazonDmSv20160101StopDataMigration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDataMigrationRequest](src/AmazonDms/Requests/DataMigrationApi/StopDataMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StopDataMigrationError](src/AmazonDms/Errors/StopDataMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopDataMigrationError&gt;&gt; StopDataMigrationAsResult(StopDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataProviderApi

> Source: [DataProviderApi](src/AmazonDms/Api/DataProviderApi.cs)

<details>
<summary><code>Task CreateDataProvider(CreateDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data provider using the provided settings. A data provider stores a data store type and location information about your database. Required permissions: dms:CreateDataProvider. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataProviderApi.CreateDataProvider(new CreateDataProviderRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceDataProviderApi.AmazonDmSv20160101CreateDataProvider,
    });
}
catch (ApiException<CreateDataProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataProviderApi.CreateDataProviderAsResult(new CreateDataProviderRequest
{
    XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceDataProviderApi.AmazonDmSv20160101CreateDataProvider,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataProviderRequest](src/AmazonDms/Requests/DataProviderApi/CreateDataProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateDataProviderError](src/AmazonDms/Errors/CreateDataProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDataProviderError&gt;&gt; CreateDataProviderAsResult(CreateDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDataProvider(DeleteDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified data provider. Required permissions: dms:DeleteDataProvider. For more information, see Actions, resources, and condition keys for Database Migration Service. All migration projects associated with the data provider must be deleted or modified before you can delete the data provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataProviderApi.DeleteDataProvider(new DeleteDataProviderRequest
    {
        XAmzTarget = XAmzTargetDeleteDataProvider.AmazonDmSv20160101DeleteDataProvider,
    });
}
catch (ApiException<DeleteDataProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataProviderApi.DeleteDataProviderAsResult(new DeleteDataProviderRequest
{
    XAmzTarget = XAmzTargetDeleteDataProvider.AmazonDmSv20160101DeleteDataProvider,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataProviderRequest](src/AmazonDms/Requests/DataProviderApi/DeleteDataProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteDataProviderError](src/AmazonDms/Errors/DeleteDataProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDataProviderError&gt;&gt; DeleteDataProviderAsResult(DeleteDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDataProviders(DescribeDataProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of data providers for your account in the current region. Required permissions: dms:ListDataProviders. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataProviderApi.DescribeDataProviders(new DescribeDataProvidersRequest
    {
        XAmzTarget = XAmzTargetDescribeDataProviders.AmazonDmSv20160101DescribeDataProviders,
    });
}
catch (ApiException<DescribeDataProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataProviderApi.DescribeDataProvidersAsResult(new DescribeDataProvidersRequest
{
    XAmzTarget = XAmzTargetDescribeDataProviders.AmazonDmSv20160101DescribeDataProviders,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDataProvidersRequest](src/AmazonDms/Requests/DataProviderApi/DescribeDataProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeDataProvidersError](src/AmazonDms/Errors/DescribeDataProvidersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDataProvidersError&gt;&gt; DescribeDataProvidersAsResult(DescribeDataProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDataProvider(ModifyDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified data provider using the provided settings. Required permissions: dms:UpdateDataProvider. For more information, see Actions, resources, and condition keys for Database Migration Service. You must remove the data provider from all migration projects before you can modify it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataProviderApi.ModifyDataProvider(new ModifyDataProviderRequest
    {
        XAmzTarget = XAmzTargetModifyDataProvider.AmazonDmSv20160101ModifyDataProvider,
    });
}
catch (ApiException<ModifyDataProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataProviderApi.ModifyDataProviderAsResult(new ModifyDataProviderRequest
{
    XAmzTarget = XAmzTargetModifyDataProvider.AmazonDmSv20160101ModifyDataProvider,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDataProviderRequest](src/AmazonDms/Requests/DataProviderApi/ModifyDataProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyDataProviderError](src/AmazonDms/Errors/ModifyDataProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDataProviderError&gt;&gt; ModifyDataProviderAsResult(ModifyDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Endpoints

> Source: [Endpoints](src/AmazonDms/Api/Endpoints.cs)

<details>
<summary><code>Task CreateEndpoint2(CreateEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an endpoint using the provided settings. For a MySQL source or target endpoint, don't explicitly specify the database using the DatabaseName request parameter on the CreateEndpoint API call. Specifying DatabaseName when you create a MySQL endpoint replicates all the task tables to this single database. For MySQL endpoints, you specify the database only when you specify the schema in the table-mapping rules of the DMS task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Endpoints.CreateEndpoint2(new CreateEndpoint2Request
    {
        XAmzTarget = XAmzTargetCreateEndpoint.AmazonDmSv20160101CreateEndpoint,
    });
}
catch (ApiException<CreateEndpoint2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.CreateEndpoint2AsResult(new CreateEndpoint2Request
{
    XAmzTarget = XAmzTargetCreateEndpoint.AmazonDmSv20160101CreateEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEndpoint2Request](src/AmazonDms/Requests/Endpoints/CreateEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateEndpoint2Error](src/AmazonDms/Errors/CreateEndpoint2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateEndpoint2Error&gt;&gt; CreateEndpoint2AsResult(CreateEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEndpoint2(DeleteEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified endpoint. All tasks associated with the endpoint must be deleted before you can delete the endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Endpoints.DeleteEndpoint2(new DeleteEndpoint2Request
    {
        XAmzTarget = XAmzTargetDeleteEndpoint.AmazonDmSv20160101DeleteEndpoint,
    });
}
catch (ApiException<DeleteEndpoint2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.DeleteEndpoint2AsResult(new DeleteEndpoint2Request
{
    XAmzTarget = XAmzTargetDeleteEndpoint.AmazonDmSv20160101DeleteEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEndpoint2Request](src/AmazonDms/Requests/Endpoints/DeleteEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteEndpoint2Error](src/AmazonDms/Errors/DeleteEndpoint2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteEndpoint2Error&gt;&gt; DeleteEndpoint2AsResult(DeleteEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEndpoints2(DescribeEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the endpoints for your account in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Endpoints.DescribeEndpoints2(new DescribeEndpoints2Request
    {
        XAmzTarget = XAmzTargetDescribeEndpoints.AmazonDmSv20160101DescribeEndpoints,
    });
}
catch (ApiException<DescribeEndpoints2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.DescribeEndpoints2AsResult(new DescribeEndpoints2Request
{
    XAmzTarget = XAmzTargetDescribeEndpoints.AmazonDmSv20160101DescribeEndpoints,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpoints2Request](src/AmazonDms/Requests/Endpoints/DescribeEndpoints2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeEndpoints2Error](src/AmazonDms/Errors/DescribeEndpoints2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEndpoints2Error&gt;&gt; DescribeEndpoints2AsResult(DescribeEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyEndpoint2(ModifyEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified endpoint. For a MySQL source or target endpoint, don't explicitly specify the database using the DatabaseName request parameter on the ModifyEndpoint API call. Specifying DatabaseName when you modify a MySQL endpoint replicates all the task tables to this single database. For MySQL endpoints, you specify the database only when you specify the schema in the table-mapping rules of the DMS task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Endpoints.ModifyEndpoint2(new ModifyEndpoint2Request
    {
        XAmzTarget = XAmzTargetModifyEndpoint.AmazonDmSv20160101ModifyEndpoint,
    });
}
catch (ApiException<ModifyEndpoint2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.ModifyEndpoint2AsResult(new ModifyEndpoint2Request
{
    XAmzTarget = XAmzTargetModifyEndpoint.AmazonDmSv20160101ModifyEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyEndpoint2Request](src/AmazonDms/Requests/Endpoints/ModifyEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyEndpoint2Error](src/AmazonDms/Errors/ModifyEndpoint2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyEndpoint2Error&gt;&gt; ModifyEndpoint2AsResult(ModifyEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InstanceProfileApi

> Source: [InstanceProfileApi](src/AmazonDms/Api/InstanceProfileApi.cs)

<details>
<summary><code>Task CreateInstanceProfile(CreateInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the instance profile using the specified parameters. Required permissions: dms:CreateInstanceProfile. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.CreateInstanceProfile(new CreateInstanceProfileRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi.AmazonDmSv20160101CreateInstanceProfile,
    });
}
catch (ApiException<CreateInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.CreateInstanceProfileAsResult(new CreateInstanceProfileRequest
{
    XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi.AmazonDmSv20160101CreateInstanceProfile,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInstanceProfileRequest](src/AmazonDms/Requests/InstanceProfileApi/CreateInstanceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateInstanceProfileError](src/AmazonDms/Errors/CreateInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateInstanceProfileError&gt;&gt; CreateInstanceProfileAsResult(CreateInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteInstanceProfile(DeleteInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified instance profile. Required permissions: dms:DeleteInstanceProfile. For more information, see Actions, resources, and condition keys for Database Migration Service. All migration projects associated with the instance profile must be deleted or modified before you can delete the instance profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.DeleteInstanceProfile(new DeleteInstanceProfileRequest
    {
        XAmzTarget = XAmzTargetDeleteInstanceProfile.AmazonDmSv20160101DeleteInstanceProfile,
    });
}
catch (ApiException<DeleteInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.DeleteInstanceProfileAsResult(new DeleteInstanceProfileRequest
{
    XAmzTarget = XAmzTargetDeleteInstanceProfile.AmazonDmSv20160101DeleteInstanceProfile,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInstanceProfileRequest](src/AmazonDms/Requests/InstanceProfileApi/DeleteInstanceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteInstanceProfileError](src/AmazonDms/Errors/DeleteInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteInstanceProfileError&gt;&gt; DeleteInstanceProfileAsResult(DeleteInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInstanceProfiles(DescribeInstanceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of instance profiles for your account in the current region. Required permissions: dms:ListInstanceProfiles. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.DescribeInstanceProfiles(new DescribeInstanceProfilesRequest
    {
        XAmzTarget = XAmzTargetDescribeInstanceProfiles.AmazonDmSv20160101DescribeInstanceProfiles,
    });
}
catch (ApiException<DescribeInstanceProfilesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.DescribeInstanceProfilesAsResult(new DescribeInstanceProfilesRequest
{
    XAmzTarget = XAmzTargetDescribeInstanceProfiles.AmazonDmSv20160101DescribeInstanceProfiles,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInstanceProfilesRequest](src/AmazonDms/Requests/InstanceProfileApi/DescribeInstanceProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeInstanceProfilesError](src/AmazonDms/Errors/DescribeInstanceProfilesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeInstanceProfilesError&gt;&gt; DescribeInstanceProfilesAsResult(DescribeInstanceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyInstanceProfile(ModifyInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified instance profile using the provided parameters. Required permissions: dms:UpdateInstanceProfile. For more information, see Actions, resources, and condition keys for Database Migration Service. All migration projects associated with the instance profile must be deleted or modified before you can modify the instance profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.ModifyInstanceProfile(new ModifyInstanceProfileRequest
    {
        XAmzTarget = XAmzTargetModifyInstanceProfile.AmazonDmSv20160101ModifyInstanceProfile,
    });
}
catch (ApiException<ModifyInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.ModifyInstanceProfileAsResult(new ModifyInstanceProfileRequest
{
    XAmzTarget = XAmzTargetModifyInstanceProfile.AmazonDmSv20160101ModifyInstanceProfile,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyInstanceProfileRequest](src/AmazonDms/Requests/InstanceProfileApi/ModifyInstanceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyInstanceProfileError](src/AmazonDms/Errors/ModifyInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyInstanceProfileError&gt;&gt; ModifyInstanceProfileAsResult(ModifyInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetadataModelAssessment

> Source: [MetadataModelAssessment](src/AmazonDms/Api/MetadataModelAssessment.cs)

<details>
<summary><code>Task DescribeMetadataModelAssessments(DescribeMetadataModelAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of metadata model assessment requests for a migration project, initiated by StartMetadataModelAssessment. Required permissions: dms:ListMetadataModelAssessments. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelAssessment.DescribeMetadataModelAssessments(new DescribeMetadataModelAssessmentsRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi.AmazonDmSv20160101DescribeMetadataModelAssessments,
    });
}
catch (ApiException<DescribeMetadataModelAssessmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelAssessment.DescribeMetadataModelAssessmentsAsResult(
    new DescribeMetadataModelAssessmentsRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi.AmazonDmSv20160101DescribeMetadataModelAssessments,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelAssessmentsRequest](src/AmazonDms/Requests/MetadataModelAssessment/DescribeMetadataModelAssessmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelAssessmentsError](src/AmazonDms/Errors/DescribeMetadataModelAssessmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelAssessmentsError&gt;&gt; DescribeMetadataModelAssessmentsAsResult(DescribeMetadataModelAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportMetadataModelAssessment(ExportMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Saves a copy of a database migration assessment report to your Amazon S3 bucket. DMS can save your assessment report as a comma-separated value (CSV) or a PDF file. Required permissions: dms:ExportMetadataModelAssessment. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelAssessment.ExportMetadataModelAssessment(new ExportMetadataModelAssessmentRequest
    {
        XAmzTarget = XAmzTargetExportMetadataModelAssessment.AmazonDmSv20160101ExportMetadataModelAssessment,
    });
}
catch (ApiException<ExportMetadataModelAssessmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelAssessment.ExportMetadataModelAssessmentAsResult(
    new ExportMetadataModelAssessmentRequest
    {
        XAmzTarget = XAmzTargetExportMetadataModelAssessment.AmazonDmSv20160101ExportMetadataModelAssessment,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportMetadataModelAssessmentRequest](src/AmazonDms/Requests/MetadataModelAssessment/ExportMetadataModelAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ExportMetadataModelAssessmentError](src/AmazonDms/Errors/ExportMetadataModelAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ExportMetadataModelAssessmentError&gt;&gt; ExportMetadataModelAssessmentAsResult(ExportMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMetadataModelAssessment(StartMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues an assessment of the selected source metadata models (database objects such as tables, views, and procedures) to evaluate conversion complexity to the target database format. If other requests created by Start* operations are already in the migration project's queue, the assessment begins after they complete. The assessment request loads metadata models that are not yet in the metadata tree, but does not reload metadata models that are already present. If your source database has changed since the metadata was loaded, refresh the affected metadata models with StartMetadataModelImport before calling this operation. To check the status of the assessment request, call DescribeMetadataModelAssessments using the returned RequestIdentifier as a filter. To export the conversion assessment report after the request completes successfully, call ExportMetadataModelAssessment. Required permissions: dms:StartMetadataModelAssessment. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelAssessment.StartMetadataModelAssessment(new StartMetadataModelAssessmentRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelAssessment.AmazonDmSv20160101StartMetadataModelAssessment,
    });
}
catch (ApiException<StartMetadataModelAssessmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelAssessment.StartMetadataModelAssessmentAsResult(
    new StartMetadataModelAssessmentRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelAssessment.AmazonDmSv20160101StartMetadataModelAssessment,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetadataModelAssessmentRequest](src/AmazonDms/Requests/MetadataModelAssessment/StartMetadataModelAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartMetadataModelAssessmentError](src/AmazonDms/Errors/StartMetadataModelAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMetadataModelAssessmentError&gt;&gt; StartMetadataModelAssessmentAsResult(StartMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetadataModelConversion

> Source: [MetadataModelConversion](src/AmazonDms/Api/MetadataModelConversion.cs)

<details>
<summary><code>Task CancelMetadataModelConversion(CancelMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a single metadata model conversion operation that was started with StartMetadataModelConversion. Required permissions: dms:CancelMetadataModelConversion. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelConversion.CancelMetadataModelConversion(new CancelMetadataModelConversionRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi.AmazonDmSv20160101CancelMetadataModelConversion,
    });
}
catch (ApiException<CancelMetadataModelConversionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelConversion.CancelMetadataModelConversionAsResult(
    new CancelMetadataModelConversionRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi.AmazonDmSv20160101CancelMetadataModelConversion,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelMetadataModelConversionRequest](src/AmazonDms/Requests/MetadataModelConversion/CancelMetadataModelConversionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CancelMetadataModelConversionError](src/AmazonDms/Errors/CancelMetadataModelConversionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelMetadataModelConversionError&gt;&gt; CancelMetadataModelConversionAsResult(CancelMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetadataModelConversions(DescribeMetadataModelConversionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of metadata model conversion requests for a migration project, initiated by StartMetadataModelConversion. To cancel a queued or in-progress request, call CancelMetadataModelConversion. Required permissions: dms:ListMetadataModelConversions. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelConversion.DescribeMetadataModelConversions(new DescribeMetadataModelConversionsRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelConversions.AmazonDmSv20160101DescribeMetadataModelConversions,
    });
}
catch (ApiException<DescribeMetadataModelConversionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelConversion.DescribeMetadataModelConversionsAsResult(
    new DescribeMetadataModelConversionsRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelConversions.AmazonDmSv20160101DescribeMetadataModelConversions,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelConversionsRequest](src/AmazonDms/Requests/MetadataModelConversion/DescribeMetadataModelConversionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelConversionsError](src/AmazonDms/Errors/DescribeMetadataModelConversionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelConversionsError&gt;&gt; DescribeMetadataModelConversionsAsResult(DescribeMetadataModelConversionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMetadataModelConversion(StartMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues a conversion of the selected source metadata models (database objects such as tables, views, and procedures) to the target database format. If other requests created by Start* operations are already in the migration project's queue, the conversion begins after they complete. The conversion request loads metadata models that are not yet in the metadata tree, but does not reload metadata models that are already present. If your source database has changed since the metadata was loaded, refresh the affected metadata models with StartMetadataModelImport before calling this operation. If converted objects already exist in the target metadata tree, the conversion overwrites them, including any manual edits. To check the status of the conversion request, call DescribeMetadataModelConversions using the returned RequestIdentifier as a filter. To cancel a queued or in-progress request, call CancelMetadataModelConversion with the returned RequestIdentifier. After the conversion completes successfully: To export a post-conversion assessment report, call ExportMetadataModelAssessment. To retrieve converted code, use any of the following options: DescribeMetadataModel and DescribeMetadata

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelConversion.StartMetadataModelConversion(new StartMetadataModelConversionRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelConversion.AmazonDmSv20160101StartMetadataModelConversion,
    });
}
catch (ApiException<StartMetadataModelConversionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelConversion.StartMetadataModelConversionAsResult(
    new StartMetadataModelConversionRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelConversion.AmazonDmSv20160101StartMetadataModelConversion,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetadataModelConversionRequest](src/AmazonDms/Requests/MetadataModelConversion/StartMetadataModelConversionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartMetadataModelConversionError](src/AmazonDms/Errors/StartMetadataModelConversionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMetadataModelConversionError&gt;&gt; StartMetadataModelConversionAsResult(StartMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetadataModelCreation

> Source: [MetadataModelCreation](src/AmazonDms/Api/MetadataModelCreation.cs)

<details>
<summary><code>Task CancelMetadataModelCreation(CancelMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a single metadata model creation operation that was started with StartMetadataModelCreation. Required permissions: dms:CancelMetadataModelCreation. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelCreation.CancelMetadataModelCreation(new CancelMetadataModelCreationRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi.AmazonDmSv20160101CancelMetadataModelCreation,
    });
}
catch (ApiException<CancelMetadataModelCreationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelCreation.CancelMetadataModelCreationAsResult(
    new CancelMetadataModelCreationRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi.AmazonDmSv20160101CancelMetadataModelCreation,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelMetadataModelCreationRequest](src/AmazonDms/Requests/MetadataModelCreation/CancelMetadataModelCreationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CancelMetadataModelCreationError](src/AmazonDms/Errors/CancelMetadataModelCreationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelMetadataModelCreationError&gt;&gt; CancelMetadataModelCreationAsResult(CancelMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetadataModelCreations(DescribeMetadataModelCreationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of metadata model creation requests for a migration project, initiated by StartMetadataModelCreation. To cancel a queued or in-progress request, call CancelMetadataModelCreation. Required permissions: dms:DescribeMetadataModelCreations. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelCreation.DescribeMetadataModelCreations(new DescribeMetadataModelCreationsRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelCreations.AmazonDmSv20160101DescribeMetadataModelCreations,
    });
}
catch (ApiException<DescribeMetadataModelCreationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelCreation.DescribeMetadataModelCreationsAsResult(
    new DescribeMetadataModelCreationsRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelCreations.AmazonDmSv20160101DescribeMetadataModelCreations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelCreationsRequest](src/AmazonDms/Requests/MetadataModelCreation/DescribeMetadataModelCreationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelCreationsError](src/AmazonDms/Errors/DescribeMetadataModelCreationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelCreationsError&gt;&gt; DescribeMetadataModelCreationsAsResult(DescribeMetadataModelCreationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMetadataModelCreation(StartMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues the creation of a metadata model in the source metadata tree. If other requests created by Start* operations are already in the migration project's queue, the creation begins after they complete. This operation supports only Microsoft SQL Server to Aurora PostgreSQL and Microsoft SQL Server to Amazon RDS for PostgreSQL conversion paths. To check the status of the creation request, call DescribeMetadataModelCreations using the returned RequestIdentifier as a filter. To cancel a queued or in-progress request, call CancelMetadataModelCreation with the returned RequestIdentifier. Calling StartMetadataModelImport with Refresh deletes metadata models created by this operation. After the creation completes successfully: To evaluate conversion complexity, call StartMetadataModelAssessment. To convert to the target database format, call StartMetadataModelConversion. Required permissions: dms:StartMetadataModelCreation. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataModelCreation.StartMetadataModelCreation(new StartMetadataModelCreationRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelCreation.AmazonDmSv20160101StartMetadataModelCreation,
    });
}
catch (ApiException<StartMetadataModelCreationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetadataModelCreation.StartMetadataModelCreationAsResult(new StartMetadataModelCreationRequest
{
    XAmzTarget = XAmzTargetStartMetadataModelCreation.AmazonDmSv20160101StartMetadataModelCreation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetadataModelCreationRequest](src/AmazonDms/Requests/MetadataModelCreation/StartMetadataModelCreationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartMetadataModelCreationError](src/AmazonDms/Errors/StartMetadataModelCreationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMetadataModelCreationError&gt;&gt; StartMetadataModelCreationAsResult(StartMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MigrationProjectApi

> Source: [MigrationProjectApi](src/AmazonDms/Api/MigrationProjectApi.cs)

<details>
<summary><code>Task CreateMigrationProject(CreateMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the migration project using the specified parameters. You can run this action only after you create an instance profile and data providers using CreateInstanceProfile and CreateDataProvider. Required permissions: dms:CreateMigrationProject. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MigrationProjectApi.CreateMigrationProject(new CreateMigrationProjectRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi.AmazonDmSv20160101CreateMigrationProject,
    });
}
catch (ApiException<CreateMigrationProjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MigrationProjectApi.CreateMigrationProjectAsResult(new CreateMigrationProjectRequest
{
    XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi.AmazonDmSv20160101CreateMigrationProject,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMigrationProjectRequest](src/AmazonDms/Requests/MigrationProjectApi/CreateMigrationProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateMigrationProjectError](src/AmazonDms/Errors/CreateMigrationProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateMigrationProjectError&gt;&gt; CreateMigrationProjectAsResult(CreateMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteMigrationProject(DeleteMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified migration project. Required permissions: dms:DeleteMigrationProject. For more information, see Actions, resources, and condition keys for Database Migration Service. The migration project must be closed before you can delete it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MigrationProjectApi.DeleteMigrationProject(new DeleteMigrationProjectRequest
    {
        XAmzTarget = XAmzTargetDeleteMigrationProject.AmazonDmSv20160101DeleteMigrationProject,
    });
}
catch (ApiException<DeleteMigrationProjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MigrationProjectApi.DeleteMigrationProjectAsResult(new DeleteMigrationProjectRequest
{
    XAmzTarget = XAmzTargetDeleteMigrationProject.AmazonDmSv20160101DeleteMigrationProject,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMigrationProjectRequest](src/AmazonDms/Requests/MigrationProjectApi/DeleteMigrationProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteMigrationProjectError](src/AmazonDms/Errors/DeleteMigrationProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteMigrationProjectError&gt;&gt; DeleteMigrationProjectAsResult(DeleteMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMigrationProjects(DescribeMigrationProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of migration projects for your account in the current region. Required permissions: dms:ListMigrationProjects. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MigrationProjectApi.DescribeMigrationProjects(new DescribeMigrationProjectsRequest
    {
        XAmzTarget = XAmzTargetDescribeMigrationProjects.AmazonDmSv20160101DescribeMigrationProjects,
    });
}
catch (ApiException<DescribeMigrationProjectsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MigrationProjectApi.DescribeMigrationProjectsAsResult(new DescribeMigrationProjectsRequest
{
    XAmzTarget = XAmzTargetDescribeMigrationProjects.AmazonDmSv20160101DescribeMigrationProjects,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMigrationProjectsRequest](src/AmazonDms/Requests/MigrationProjectApi/DescribeMigrationProjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMigrationProjectsError](src/AmazonDms/Errors/DescribeMigrationProjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMigrationProjectsError&gt;&gt; DescribeMigrationProjectsAsResult(DescribeMigrationProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyMigrationProject(ModifyMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified migration project using the provided parameters. Required permissions: dms:UpdateMigrationProject. For more information, see Actions, resources, and condition keys for Database Migration Service. The migration project must be closed before you can modify it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MigrationProjectApi.ModifyMigrationProject(new ModifyMigrationProjectRequest
    {
        XAmzTarget = XAmzTargetModifyMigrationProject.AmazonDmSv20160101ModifyMigrationProject,
    });
}
catch (ApiException<ModifyMigrationProjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MigrationProjectApi.ModifyMigrationProjectAsResult(new ModifyMigrationProjectRequest
{
    XAmzTarget = XAmzTargetModifyMigrationProject.AmazonDmSv20160101ModifyMigrationProject,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyMigrationProjectRequest](src/AmazonDms/Requests/MigrationProjectApi/ModifyMigrationProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyMigrationProjectError](src/AmazonDms/Errors/ModifyMigrationProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyMigrationProjectError&gt;&gt; ModifyMigrationProjectAsResult(ModifyMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDms/Api/Operations.cs)

<details>
<summary><code>Task DescribeConversionConfiguration(DescribeConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns configuration parameters for a schema conversion project. Required permissions: dms:DescribeConversionConfiguration. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeConversionConfiguration(new DescribeConversionConfigurationRequest
    {
        XAmzTarget = XAmzTargetDescribeConversionConfiguration.AmazonDmSv20160101DescribeConversionConfiguration,
    });
}
catch (ApiException<DescribeConversionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeConversionConfigurationAsResult(new DescribeConversionConfigurationRequest
{
    XAmzTarget = XAmzTargetDescribeConversionConfiguration.AmazonDmSv20160101DescribeConversionConfiguration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConversionConfigurationRequest](src/AmazonDms/Requests/Operations/DescribeConversionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeConversionConfigurationError](src/AmazonDms/Errors/DescribeConversionConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeConversionConfigurationError&gt;&gt; DescribeConversionConfigurationAsResult(DescribeConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEngineVersions(DescribeEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the replication instance versions used in the project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEngineVersions(new DescribeEngineVersionsRequest
    {
        XAmzTarget = XAmzTargetDescribeEngineVersions.AmazonDmSv20160101DescribeEngineVersions,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEngineVersionsAsResult(new DescribeEngineVersionsRequest
{
    XAmzTarget = XAmzTargetDescribeEngineVersions.AmazonDmSv20160101DescribeEngineVersions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEngineVersionsRequest](src/AmazonDms/Requests/Operations/DescribeEngineVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEngineVersionsAsResult(DescribeEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeExtensionPackAssociations(DescribeExtensionPackAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of extension pack installation requests for a migration project, initiated by StartExtensionPackAssociation. Required permissions: dms:ListExtensionPacks. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeExtensionPackAssociations(new DescribeExtensionPackAssociationsRequest
    {
        XAmzTarget = XAmzTargetDescribeExtensionPackAssociations.AmazonDmSv20160101DescribeExtensionPackAssociations,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeExtensionPackAssociationsAsResult(
    new DescribeExtensionPackAssociationsRequest
    {
        XAmzTarget = XAmzTargetDescribeExtensionPackAssociations.AmazonDmSv20160101DescribeExtensionPackAssociations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeExtensionPackAssociationsRequest](src/AmazonDms/Requests/Operations/DescribeExtensionPackAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDms/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeExtensionPackAssociationsAsResult(DescribeExtensionPackAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetadataModel(DescribeMetadataModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets detailed information about the specified metadata model, including its definition and corresponding converted objects in the target database if applicable. Required permissions: dms:DescribeMetadataModel. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeMetadataModel(new DescribeMetadataModelRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModel.AmazonDmSv20160101DescribeMetadataModel,
    });
}
catch (ApiException<DescribeMetadataModelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeMetadataModelAsResult(new DescribeMetadataModelRequest
{
    XAmzTarget = XAmzTargetDescribeMetadataModel.AmazonDmSv20160101DescribeMetadataModel,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelRequest](src/AmazonDms/Requests/Operations/DescribeMetadataModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelError](src/AmazonDms/Errors/DescribeMetadataModelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelError&gt;&gt; DescribeMetadataModelAsResult(DescribeMetadataModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetadataModelChildren(DescribeMetadataModelChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of child metadata models for the specified metadata model in the database hierarchy. Required permissions: dms:DescribeMetadataModelChildren. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeMetadataModelChildren(new DescribeMetadataModelChildrenRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelChildren.AmazonDmSv20160101DescribeMetadataModelChildren,
    });
}
catch (ApiException<DescribeMetadataModelChildrenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeMetadataModelChildrenAsResult(new DescribeMetadataModelChildrenRequest
{
    XAmzTarget = XAmzTargetDescribeMetadataModelChildren.AmazonDmSv20160101DescribeMetadataModelChildren,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelChildrenRequest](src/AmazonDms/Requests/Operations/DescribeMetadataModelChildrenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelChildrenError](src/AmazonDms/Errors/DescribeMetadataModelChildrenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelChildrenError&gt;&gt; DescribeMetadataModelChildrenAsResult(DescribeMetadataModelChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetadataModelExportsAsScript(DescribeMetadataModelExportsAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of metadata model export requests for a migration project, initiated by StartMetadataModelExportAsScript. Required permissions: dms:ListMetadataModelExports. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeMetadataModelExportsAsScript(new DescribeMetadataModelExportsAsScriptRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelExportsAsScript.AmazonDmSv20160101DescribeMetadataModelExportsAsScript,
    });
}
catch (ApiException<DescribeMetadataModelExportsAsScriptError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeMetadataModelExportsAsScriptAsResult(
    new DescribeMetadataModelExportsAsScriptRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelExportsAsScript.AmazonDmSv20160101DescribeMetadataModelExportsAsScript,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelExportsAsScriptRequest](src/AmazonDms/Requests/Operations/DescribeMetadataModelExportsAsScriptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelExportsAsScriptError](src/AmazonDms/Errors/DescribeMetadataModelExportsAsScriptError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelExportsAsScriptError&gt;&gt; DescribeMetadataModelExportsAsScriptAsResult(DescribeMetadataModelExportsAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetadataModelExportsToTarget(DescribeMetadataModelExportsToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of metadata model export requests for a migration project, initiated by StartMetadataModelExportToTarget. Required permissions: dms:ListMetadataModelExports. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeMetadataModelExportsToTarget(new DescribeMetadataModelExportsToTargetRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelExportsToTarget.AmazonDmSv20160101DescribeMetadataModelExportsToTarget,
    });
}
catch (ApiException<DescribeMetadataModelExportsToTargetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeMetadataModelExportsToTargetAsResult(
    new DescribeMetadataModelExportsToTargetRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelExportsToTarget.AmazonDmSv20160101DescribeMetadataModelExportsToTarget,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelExportsToTargetRequest](src/AmazonDms/Requests/Operations/DescribeMetadataModelExportsToTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelExportsToTargetError](src/AmazonDms/Errors/DescribeMetadataModelExportsToTargetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelExportsToTargetError&gt;&gt; DescribeMetadataModelExportsToTargetAsResult(DescribeMetadataModelExportsToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetadataModelImports(DescribeMetadataModelImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of metadata model import requests for a migration project, initiated by StartMetadataModelImport. Required permissions: dms:DescribeMetadataModelImports. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeMetadataModelImports(new DescribeMetadataModelImportsRequest
    {
        XAmzTarget = XAmzTargetDescribeMetadataModelImports.AmazonDmSv20160101DescribeMetadataModelImports,
    });
}
catch (ApiException<DescribeMetadataModelImportsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeMetadataModelImportsAsResult(new DescribeMetadataModelImportsRequest
{
    XAmzTarget = XAmzTargetDescribeMetadataModelImports.AmazonDmSv20160101DescribeMetadataModelImports,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetadataModelImportsRequest](src/AmazonDms/Requests/Operations/DescribeMetadataModelImportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeMetadataModelImportsError](src/AmazonDms/Errors/DescribeMetadataModelImportsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetadataModelImportsError&gt;&gt; DescribeMetadataModelImportsAsResult(DescribeMetadataModelImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationTableStatistics(DescribeReplicationTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns table and schema statistics for one or more provisioned replications that use a given DMS Serverless replication configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeReplicationTableStatistics(new DescribeReplicationTableStatisticsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationTableStatistics.AmazonDmSv20160101DescribeReplicationTableStatistics,
    });
}
catch (ApiException<DescribeReplicationTableStatisticsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeReplicationTableStatisticsAsResult(
    new DescribeReplicationTableStatisticsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationTableStatistics.AmazonDmSv20160101DescribeReplicationTableStatistics,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationTableStatisticsRequest](src/AmazonDms/Requests/Operations/DescribeReplicationTableStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationTableStatisticsError](src/AmazonDms/Errors/DescribeReplicationTableStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationTableStatisticsError&gt;&gt; DescribeReplicationTableStatisticsAsResult(DescribeReplicationTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTargetSelectionRules(GetTargetSelectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Converts source selection rules into their target counterparts for schema conversion operations. Required permissions: dms:GetTargetSelectionRules. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetTargetSelectionRules(new GetTargetSelectionRulesRequest
    {
        XAmzTarget = XAmzTargetGetTargetSelectionRules.AmazonDmSv20160101GetTargetSelectionRules,
    });
}
catch (ApiException<GetTargetSelectionRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTargetSelectionRulesAsResult(new GetTargetSelectionRulesRequest
{
    XAmzTarget = XAmzTargetGetTargetSelectionRules.AmazonDmSv20160101GetTargetSelectionRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTargetSelectionRulesRequest](src/AmazonDms/Requests/Operations/GetTargetSelectionRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[GetTargetSelectionRulesError](src/AmazonDms/Errors/GetTargetSelectionRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetTargetSelectionRulesError&gt;&gt; GetTargetSelectionRulesAsResult(GetTargetSelectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyConversionConfiguration(ModifyConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified schema conversion configuration using the provided parameters. Required permissions: dms:UpdateConversionConfiguration. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyConversionConfiguration(new ModifyConversionConfigurationRequest
    {
        XAmzTarget = XAmzTargetModifyConversionConfiguration.AmazonDmSv20160101ModifyConversionConfiguration,
    });
}
catch (ApiException<ModifyConversionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyConversionConfigurationAsResult(new ModifyConversionConfigurationRequest
{
    XAmzTarget = XAmzTargetModifyConversionConfiguration.AmazonDmSv20160101ModifyConversionConfiguration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyConversionConfigurationRequest](src/AmazonDms/Requests/Operations/ModifyConversionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyConversionConfigurationError](src/AmazonDms/Errors/ModifyConversionConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyConversionConfigurationError&gt;&gt; ModifyConversionConfigurationAsResult(ModifyConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MoveReplicationTask2(MoveReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Moves a replication task from its current replication instance to a different target replication instance using the specified parameters. The target replication instance must be created with the same or later DMS version as the current replication instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MoveReplicationTask2(new MoveReplicationTask2Request
    {
        XAmzTarget = XAmzTargetMoveReplicationTask.AmazonDmSv20160101MoveReplicationTask,
    });
}
catch (ApiException<MoveReplicationTask2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.MoveReplicationTask2AsResult(new MoveReplicationTask2Request
{
    XAmzTarget = XAmzTargetMoveReplicationTask.AmazonDmSv20160101MoveReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MoveReplicationTask2Request](src/AmazonDms/Requests/Operations/MoveReplicationTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[MoveReplicationTask2Error](src/AmazonDms/Errors/MoveReplicationTask2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, MoveReplicationTask2Error&gt;&gt; MoveReplicationTask2AsResult(MoveReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebootReplicationInstance2(RebootReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reboots a replication instance. Rebooting results in a momentary outage, until the replication instance becomes available again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RebootReplicationInstance2(new RebootReplicationInstance2Request
    {
        XAmzTarget = XAmzTargetRebootReplicationInstance.AmazonDmSv20160101RebootReplicationInstance,
    });
}
catch (ApiException<RebootReplicationInstance2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RebootReplicationInstance2AsResult(new RebootReplicationInstance2Request
{
    XAmzTarget = XAmzTargetRebootReplicationInstance.AmazonDmSv20160101RebootReplicationInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootReplicationInstance2Request](src/AmazonDms/Requests/Operations/RebootReplicationInstance2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RebootReplicationInstance2Error](src/AmazonDms/Errors/RebootReplicationInstance2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RebootReplicationInstance2Error&gt;&gt; RebootReplicationInstance2AsResult(RebootReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RefreshSchemas2(RefreshSchemas2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Populates the schema for the specified endpoint. This is an asynchronous operation and can take several minutes. You can check the status of this operation by calling the DescribeRefreshSchemasStatus operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RefreshSchemas2(new RefreshSchemas2Request
    {
        XAmzTarget = XAmzTargetRefreshSchemas.AmazonDmSv20160101RefreshSchemas,
    });
}
catch (ApiException<RefreshSchemas2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RefreshSchemas2AsResult(new RefreshSchemas2Request
{
    XAmzTarget = XAmzTargetRefreshSchemas.AmazonDmSv20160101RefreshSchemas,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RefreshSchemas2Request](src/AmazonDms/Requests/Operations/RefreshSchemas2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[RefreshSchemas2Error](src/AmazonDms/Errors/RefreshSchemas2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RefreshSchemas2Error&gt;&gt; RefreshSchemas2AsResult(RefreshSchemas2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ReloadReplicationTables(ReloadReplicationTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reloads the target database table with the source data for a given DMS Serverless replication configuration. You can only use this operation with a task in the RUNNING state, otherwise the service will throw an InvalidResourceStateFault exception.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ReloadReplicationTables(new ReloadReplicationTablesRequest
    {
        XAmzTarget = XAmzTargetReloadReplicationTables.AmazonDmSv20160101ReloadReplicationTables,
    });
}
catch (ApiException<ReloadReplicationTablesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ReloadReplicationTablesAsResult(new ReloadReplicationTablesRequest
{
    XAmzTarget = XAmzTargetReloadReplicationTables.AmazonDmSv20160101ReloadReplicationTables,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReloadReplicationTablesRequest](src/AmazonDms/Requests/Operations/ReloadReplicationTablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ReloadReplicationTablesError](src/AmazonDms/Errors/ReloadReplicationTablesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ReloadReplicationTablesError&gt;&gt; ReloadReplicationTablesAsResult(ReloadReplicationTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ReloadTables2(ReloadTables2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reloads the target database table with the source data. You can only use this operation with a task in the RUNNING state, otherwise the service will throw an InvalidResourceStateFault exception.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ReloadTables2(new ReloadTables2Request
    {
        XAmzTarget = XAmzTargetReloadTables.AmazonDmSv20160101ReloadTables,
    });
}
catch (ApiException<ReloadTables2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ReloadTables2AsResult(new ReloadTables2Request
{
    XAmzTarget = XAmzTargetReloadTables.AmazonDmSv20160101ReloadTables,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReloadTables2Request](src/AmazonDms/Requests/Operations/ReloadTables2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ReloadTables2Error](src/AmazonDms/Errors/ReloadTables2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ReloadTables2Error&gt;&gt; ReloadTables2AsResult(ReloadTables2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartExtensionPackAssociation(StartExtensionPackAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues the installation of the extension pack on your target database. If other requests created by Start* operations are already in the migration project's queue, the installation begins after they complete. This operation requires a non-virtual target data provider. If the extension pack already exists, the operation reinstalls it. To ensure compatibility, reconvert your database objects if the version has changed since your last conversion. For more information, see Using extension packs in DMS Schema Conversion. To check the status of the request, call DescribeExtensionPackAssociations using the returned RequestIdentifier as a filter. Required permissions: dms:AssociateExtensionPack. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartExtensionPackAssociation(new StartExtensionPackAssociationRequest
    {
        XAmzTarget = XAmzTargetStartExtensionPackAssociation.AmazonDmSv20160101StartExtensionPackAssociation,
    });
}
catch (ApiException<StartExtensionPackAssociationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartExtensionPackAssociationAsResult(new StartExtensionPackAssociationRequest
{
    XAmzTarget = XAmzTargetStartExtensionPackAssociation.AmazonDmSv20160101StartExtensionPackAssociation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartExtensionPackAssociationRequest](src/AmazonDms/Requests/Operations/StartExtensionPackAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartExtensionPackAssociationError](src/AmazonDms/Errors/StartExtensionPackAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartExtensionPackAssociationError&gt;&gt; StartExtensionPackAssociationAsResult(StartExtensionPackAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMetadataModelExportAsScript(StartMetadataModelExportAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues an export of metadata models (database objects such as tables, views, and procedures) as a data definition language (DDL) script. The script is stored as a ZIP archive in the Amazon S3 bucket associated with the migration project. If other requests created by Start* operations are already in the migration project's queue, the export begins after they complete. When exporting from the target metadata tree, the export applies only to metadata models created by conversion. Metadata models imported from the database are skipped. To check the status of the export request, call DescribeMetadataModelExportsAsScript using the returned RequestIdentifier as a filter. Required permissions: dms:StartMetadataModelExportAsScripts. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartMetadataModelExportAsScript(new StartMetadataModelExportAsScriptRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelExportAsScript.AmazonDmSv20160101StartMetadataModelExportAsScript,
    });
}
catch (ApiException<StartMetadataModelExportAsScriptError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartMetadataModelExportAsScriptAsResult(
    new StartMetadataModelExportAsScriptRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelExportAsScript.AmazonDmSv20160101StartMetadataModelExportAsScript,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetadataModelExportAsScriptRequest](src/AmazonDms/Requests/Operations/StartMetadataModelExportAsScriptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartMetadataModelExportAsScriptError](src/AmazonDms/Errors/StartMetadataModelExportAsScriptError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMetadataModelExportAsScriptError&gt;&gt; StartMetadataModelExportAsScriptAsResult(StartMetadataModelExportAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMetadataModelExportToTarget(StartMetadataModelExportToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues an export of the selected converted metadata models (database objects such as tables, views, and procedures) to your target database. If other requests created by Start* operations are already in the migration project's queue, the export begins after they complete. This operation requires a non-virtual target data provider. The export applies only metadata models created by conversion. Metadata models imported from the database are skipped. If objects with the same name already exist on the target database, the export overwrites them. The operation installs the extension pack on the target database. For more information, see Using extension packs in DMS Schema Conversion. To check the status of the export request, call DescribeMetadataModelExportsToTarget using the returned RequestIdentifier as a filter. Required permissions: dms:StartMetadataModelExportToTarget. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartMetadataModelExportToTarget(new StartMetadataModelExportToTargetRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelExportToTarget.AmazonDmSv20160101StartMetadataModelExportToTarget,
    });
}
catch (ApiException<StartMetadataModelExportToTargetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartMetadataModelExportToTargetAsResult(
    new StartMetadataModelExportToTargetRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelExportToTarget.AmazonDmSv20160101StartMetadataModelExportToTarget,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetadataModelExportToTargetRequest](src/AmazonDms/Requests/Operations/StartMetadataModelExportToTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartMetadataModelExportToTargetError](src/AmazonDms/Errors/StartMetadataModelExportToTargetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMetadataModelExportToTargetError&gt;&gt; StartMetadataModelExportToTargetAsResult(StartMetadataModelExportToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMetadataModelImport(StartMetadataModelImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues an import of metadata models (database objects such as tables, views, and procedures) from your data provider into the metadata tree. If other requests created by Start* operations are already in the migration project's queue, the import begins after they complete. To check the status of the import request, call DescribeMetadataModelImports using the returned RequestIdentifier as a filter. Required permissions: dms:StartMetadataModelImport. For more information, see Actions, resources, and condition keys for Database Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartMetadataModelImport(new StartMetadataModelImportRequest
    {
        XAmzTarget = XAmzTargetStartMetadataModelImport.AmazonDmSv20160101StartMetadataModelImport,
    });
}
catch (ApiException<StartMetadataModelImportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartMetadataModelImportAsResult(new StartMetadataModelImportRequest
{
    XAmzTarget = XAmzTargetStartMetadataModelImport.AmazonDmSv20160101StartMetadataModelImport,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetadataModelImportRequest](src/AmazonDms/Requests/Operations/StartMetadataModelImportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartMetadataModelImportError](src/AmazonDms/Errors/StartMetadataModelImportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMetadataModelImportError&gt;&gt; StartMetadataModelImportAsResult(StartMetadataModelImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ReplicationApi

> Source: [ReplicationApi](src/AmazonDms/Api/ReplicationApi.cs)

<details>
<summary><code>Task DescribeReplications(DescribeReplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details on replication progress by returning status information for one or more provisioned DMS Serverless replications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationApi.DescribeReplications(new DescribeReplicationsRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceReplicationApi.AmazonDmSv20160101DescribeReplications,
    });
}
catch (ApiException<DescribeReplicationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationApi.DescribeReplicationsAsResult(new DescribeReplicationsRequest
{
    XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceReplicationApi.AmazonDmSv20160101DescribeReplications,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationsRequest](src/AmazonDms/Requests/ReplicationApi/DescribeReplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationsError](src/AmazonDms/Errors/DescribeReplicationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationsError&gt;&gt; DescribeReplicationsAsResult(DescribeReplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartReplication(StartReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For a given DMS Serverless replication configuration, DMS connects to the source endpoint and collects the metadata to analyze the replication workload. Using this metadata, DMS then computes and provisions the required capacity and starts replicating to the target endpoint using the server resources that DMS has provisioned for the DMS Serverless replication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationApi.StartReplication(new StartReplicationRequest
    {
        XAmzTarget = XAmzTargetStartReplication.AmazonDmSv20160101StartReplication,
    });
}
catch (ApiException<StartReplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationApi.StartReplicationAsResult(new StartReplicationRequest
{
    XAmzTarget = XAmzTargetStartReplication.AmazonDmSv20160101StartReplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReplicationRequest](src/AmazonDms/Requests/ReplicationApi/StartReplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartReplicationError](src/AmazonDms/Errors/StartReplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartReplicationError&gt;&gt; StartReplicationAsResult(StartReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopReplication(StopReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For a given DMS Serverless replication configuration, DMS stops any and all ongoing DMS Serverless replications. This command doesn't deprovision the stopped replications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationApi.StopReplication(new StopReplicationRequest
    {
        XAmzTarget = XAmzTargetStopReplication.AmazonDmSv20160101StopReplication,
    });
}
catch (ApiException<StopReplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationApi.StopReplicationAsResult(new StopReplicationRequest
{
    XAmzTarget = XAmzTargetStopReplication.AmazonDmSv20160101StopReplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopReplicationRequest](src/AmazonDms/Requests/ReplicationApi/StopReplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StopReplicationError](src/AmazonDms/Errors/StopReplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopReplicationError&gt;&gt; StopReplicationAsResult(StopReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ReplicationConfigApi

> Source: [ReplicationConfigApi](src/AmazonDms/Api/ReplicationConfigApi.cs)

<details>
<summary><code>Task CreateReplicationConfig(CreateReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a configuration that you can later provide to configure and start an DMS Serverless replication. You can also provide options to validate the configuration inputs before you start the replication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationConfigApi.CreateReplicationConfig(new CreateReplicationConfigRequest
    {
        XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi.AmazonDmSv20160101CreateReplicationConfig,
    });
}
catch (ApiException<CreateReplicationConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationConfigApi.CreateReplicationConfigAsResult(new CreateReplicationConfigRequest
{
    XAmzTarget = XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi.AmazonDmSv20160101CreateReplicationConfig,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationConfigRequest](src/AmazonDms/Requests/ReplicationConfigApi/CreateReplicationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationConfigError](src/AmazonDms/Errors/CreateReplicationConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateReplicationConfigError&gt;&gt; CreateReplicationConfigAsResult(CreateReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationConfig(DeleteReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an DMS Serverless replication configuration. This effectively deprovisions any and all replications that use this configuration. You can't delete the configuration for an DMS Serverless replication that is ongoing. You can delete the configuration when the replication is in a non-RUNNING and non-STARTING state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationConfigApi.DeleteReplicationConfig(new DeleteReplicationConfigRequest
    {
        XAmzTarget = XAmzTargetDeleteReplicationConfig.AmazonDmSv20160101DeleteReplicationConfig,
    });
}
catch (ApiException<DeleteReplicationConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationConfigApi.DeleteReplicationConfigAsResult(new DeleteReplicationConfigRequest
{
    XAmzTarget = XAmzTargetDeleteReplicationConfig.AmazonDmSv20160101DeleteReplicationConfig,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationConfigRequest](src/AmazonDms/Requests/ReplicationConfigApi/DeleteReplicationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationConfigError](src/AmazonDms/Errors/DeleteReplicationConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationConfigError&gt;&gt; DeleteReplicationConfigAsResult(DeleteReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationConfigs(DescribeReplicationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one or more existing DMS Serverless replication configurations as a list of structures.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationConfigApi.DescribeReplicationConfigs(new DescribeReplicationConfigsRequest
    {
        XAmzTarget = XAmzTargetDescribeReplicationConfigs.AmazonDmSv20160101DescribeReplicationConfigs,
    });
}
catch (ApiException<DescribeReplicationConfigsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationConfigApi.DescribeReplicationConfigsAsResult(new DescribeReplicationConfigsRequest
{
    XAmzTarget = XAmzTargetDescribeReplicationConfigs.AmazonDmSv20160101DescribeReplicationConfigs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationConfigsRequest](src/AmazonDms/Requests/ReplicationConfigApi/DescribeReplicationConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationConfigsError](src/AmazonDms/Errors/DescribeReplicationConfigsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationConfigsError&gt;&gt; DescribeReplicationConfigsAsResult(DescribeReplicationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationConfig(ModifyReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing DMS Serverless replication configuration that you can use to start a replication. This command includes input validation and logic to check the state of any replication that uses this configuration. You can only modify a replication configuration before any replication that uses it has started. As soon as you have initially started a replication with a given configuiration, you can't modify that configuration, even if you stop it. Other run statuses that allow you to run this command include FAILED and CREATED. A provisioning state that allows you to run this command is FAILED_PROVISION.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationConfigApi.ModifyReplicationConfig(new ModifyReplicationConfigRequest
    {
        XAmzTarget = XAmzTargetModifyReplicationConfig.AmazonDmSv20160101ModifyReplicationConfig,
    });
}
catch (ApiException<ModifyReplicationConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationConfigApi.ModifyReplicationConfigAsResult(new ModifyReplicationConfigRequest
{
    XAmzTarget = XAmzTargetModifyReplicationConfig.AmazonDmSv20160101ModifyReplicationConfig,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationConfigRequest](src/AmazonDms/Requests/ReplicationConfigApi/ModifyReplicationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationConfigError](src/AmazonDms/Errors/ModifyReplicationConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationConfigError&gt;&gt; ModifyReplicationConfigAsResult(ModifyReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ReplicationInstances

> Source: [ReplicationInstances](src/AmazonDms/Api/ReplicationInstances.cs)

<details>
<summary><code>Task CreateReplicationInstance2(CreateReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the replication instance using the specified parameters. DMS requires that your account have certain roles with appropriate permissions before you can create a replication instance. For information on the required roles, see Creating the IAM Roles to Use With the CLI and DMS API. For information on the required permissions, see IAM Permissions Needed to Use DMS. If you don't specify a version when creating a replication instance, DMS will create the instance using the default engine version. For information about the default engine version, see Release Notes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationInstances.CreateReplicationInstance2(new CreateReplicationInstance2Request
    {
        XAmzTarget = XAmzTargetCreateReplicationInstance.AmazonDmSv20160101CreateReplicationInstance,
    });
}
catch (ApiException<CreateReplicationInstance2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationInstances.CreateReplicationInstance2AsResult(new CreateReplicationInstance2Request
{
    XAmzTarget = XAmzTargetCreateReplicationInstance.AmazonDmSv20160101CreateReplicationInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationInstance2Request](src/AmazonDms/Requests/ReplicationInstances/CreateReplicationInstance2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationInstance2Error](src/AmazonDms/Errors/CreateReplicationInstance2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateReplicationInstance2Error&gt;&gt; CreateReplicationInstance2AsResult(CreateReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationInstance2(DeleteReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified replication instance. You must delete any migration tasks that are associated with the replication instance before you can delete it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationInstances.DeleteReplicationInstance2(new DeleteReplicationInstance2Request
    {
        XAmzTarget = XAmzTargetDeleteReplicationInstance.AmazonDmSv20160101DeleteReplicationInstance,
    });
}
catch (ApiException<DeleteReplicationInstance2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationInstances.DeleteReplicationInstance2AsResult(new DeleteReplicationInstance2Request
{
    XAmzTarget = XAmzTargetDeleteReplicationInstance.AmazonDmSv20160101DeleteReplicationInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationInstance2Request](src/AmazonDms/Requests/ReplicationInstances/DeleteReplicationInstance2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationInstance2Error](src/AmazonDms/Errors/DeleteReplicationInstance2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationInstance2Error&gt;&gt; DeleteReplicationInstance2AsResult(DeleteReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationInstances2(DescribeReplicationInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about replication instances for your account in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationInstances.DescribeReplicationInstances2(new DescribeReplicationInstances2Request
    {
        XAmzTarget = XAmzTargetDescribeReplicationInstances.AmazonDmSv20160101DescribeReplicationInstances,
    });
}
catch (ApiException<DescribeReplicationInstances2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationInstances.DescribeReplicationInstances2AsResult(
    new DescribeReplicationInstances2Request
    {
        XAmzTarget = XAmzTargetDescribeReplicationInstances.AmazonDmSv20160101DescribeReplicationInstances,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationInstances2Request](src/AmazonDms/Requests/ReplicationInstances/DescribeReplicationInstances2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationInstances2Error](src/AmazonDms/Errors/DescribeReplicationInstances2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationInstances2Error&gt;&gt; DescribeReplicationInstances2AsResult(DescribeReplicationInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationInstance2(ModifyReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the replication instance to apply new settings. You can change one or more parameters by specifying these parameters and the new values in the request. Some settings are applied during the maintenance window.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationInstances.ModifyReplicationInstance2(new ModifyReplicationInstance2Request
    {
        XAmzTarget = XAmzTargetModifyReplicationInstance.AmazonDmSv20160101ModifyReplicationInstance,
    });
}
catch (ApiException<ModifyReplicationInstance2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationInstances.ModifyReplicationInstance2AsResult(new ModifyReplicationInstance2Request
{
    XAmzTarget = XAmzTargetModifyReplicationInstance.AmazonDmSv20160101ModifyReplicationInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationInstance2Request](src/AmazonDms/Requests/ReplicationInstances/ModifyReplicationInstance2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationInstance2Error](src/AmazonDms/Errors/ModifyReplicationInstance2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationInstance2Error&gt;&gt; ModifyReplicationInstance2AsResult(ModifyReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ReplicationTasks

> Source: [ReplicationTasks](src/AmazonDms/Api/ReplicationTasks.cs)

<details>
<summary><code>Task CreateReplicationTask2(CreateReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a replication task using the specified parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationTasks.CreateReplicationTask2(new CreateReplicationTask2Request
    {
        XAmzTarget = XAmzTargetCreateReplicationTask.AmazonDmSv20160101CreateReplicationTask,
    });
}
catch (ApiException<CreateReplicationTask2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationTasks.CreateReplicationTask2AsResult(new CreateReplicationTask2Request
{
    XAmzTarget = XAmzTargetCreateReplicationTask.AmazonDmSv20160101CreateReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationTask2Request](src/AmazonDms/Requests/ReplicationTasks/CreateReplicationTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationTask2Error](src/AmazonDms/Errors/CreateReplicationTask2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateReplicationTask2Error&gt;&gt; CreateReplicationTask2AsResult(CreateReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationTask2(DeleteReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified replication task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationTasks.DeleteReplicationTask2(new DeleteReplicationTask2Request
    {
        XAmzTarget = XAmzTargetDeleteReplicationTask.AmazonDmSv20160101DeleteReplicationTask,
    });
}
catch (ApiException<DeleteReplicationTask2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationTasks.DeleteReplicationTask2AsResult(new DeleteReplicationTask2Request
{
    XAmzTarget = XAmzTargetDeleteReplicationTask.AmazonDmSv20160101DeleteReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationTask2Request](src/AmazonDms/Requests/ReplicationTasks/DeleteReplicationTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationTask2Error](src/AmazonDms/Errors/DeleteReplicationTask2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationTask2Error&gt;&gt; DeleteReplicationTask2AsResult(DeleteReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationTasks2(DescribeReplicationTasks2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about replication tasks for your account in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationTasks.DescribeReplicationTasks2(new DescribeReplicationTasks2Request
    {
        XAmzTarget = XAmzTargetDescribeReplicationTasks.AmazonDmSv20160101DescribeReplicationTasks,
    });
}
catch (ApiException<DescribeReplicationTasks2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationTasks.DescribeReplicationTasks2AsResult(new DescribeReplicationTasks2Request
{
    XAmzTarget = XAmzTargetDescribeReplicationTasks.AmazonDmSv20160101DescribeReplicationTasks,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationTasks2Request](src/AmazonDms/Requests/ReplicationTasks/DescribeReplicationTasks2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationTasks2Error](src/AmazonDms/Errors/DescribeReplicationTasks2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationTasks2Error&gt;&gt; DescribeReplicationTasks2AsResult(DescribeReplicationTasks2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationTask2(ModifyReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the specified replication task. You can't modify the task endpoints. The task must be stopped before you can modify it. For more information about DMS tasks, see Working with Migration Tasks in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationTasks.ModifyReplicationTask2(new ModifyReplicationTask2Request
    {
        XAmzTarget = XAmzTargetModifyReplicationTask.AmazonDmSv20160101ModifyReplicationTask,
    });
}
catch (ApiException<ModifyReplicationTask2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationTasks.ModifyReplicationTask2AsResult(new ModifyReplicationTask2Request
{
    XAmzTarget = XAmzTargetModifyReplicationTask.AmazonDmSv20160101ModifyReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationTask2Request](src/AmazonDms/Requests/ReplicationTasks/ModifyReplicationTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationTask2Error](src/AmazonDms/Errors/ModifyReplicationTask2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationTask2Error&gt;&gt; ModifyReplicationTask2AsResult(ModifyReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartReplicationTask2(StartReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the replication task. For more information about DMS tasks, see Working with Migration Tasks in the Database Migration Service User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationTasks.StartReplicationTask2(new StartReplicationTask2Request
    {
        XAmzTarget = XAmzTargetStartReplicationTask.AmazonDmSv20160101StartReplicationTask,
    });
}
catch (ApiException<StartReplicationTask2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationTasks.StartReplicationTask2AsResult(new StartReplicationTask2Request
{
    XAmzTarget = XAmzTargetStartReplicationTask.AmazonDmSv20160101StartReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReplicationTask2Request](src/AmazonDms/Requests/ReplicationTasks/StartReplicationTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StartReplicationTask2Error](src/AmazonDms/Errors/StartReplicationTask2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartReplicationTask2Error&gt;&gt; StartReplicationTask2AsResult(StartReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopReplicationTask2(StopReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the replication task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplicationTasks.StopReplicationTask2(new StopReplicationTask2Request
    {
        XAmzTarget = XAmzTargetStopReplicationTask.AmazonDmSv20160101StopReplicationTask,
    });
}
catch (ApiException<StopReplicationTask2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReplicationTasks.StopReplicationTask2AsResult(new StopReplicationTask2Request
{
    XAmzTarget = XAmzTargetStopReplicationTask.AmazonDmSv20160101StopReplicationTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopReplicationTask2Request](src/AmazonDms/Requests/ReplicationTasks/StopReplicationTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDms/Core/Exceptions/ApiException.cs)&lt;[StopReplicationTask2Error](src/AmazonDms/Errors/StopReplicationTask2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopReplicationTask2Error&gt;&gt; StopReplicationTask2AsResult(StopReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

