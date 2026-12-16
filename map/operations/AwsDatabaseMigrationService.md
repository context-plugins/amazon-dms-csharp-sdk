<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsDatabaseMigrationService — operations

Accessor: `client.AwsDatabaseMigrationService` · Source: `src/AmazonDms/Api/AwsDatabaseMigrationService.cs` · 69 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTagsToResource

- **Auth**: `options.Sigv4`
- **Signature**: `AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsToResourceError>> AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsToResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsToResourceRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/AddTagsToResourceRequest.cs` |
| `XAmzTarget` | `src/AmazonDms/Models/Enums/XAmzTarget.cs` |
| `AddTagsToResourceError` | `src/AmazonDms/Errors/AddTagsToResourceError.cs` |

### ApplyPendingMaintenanceAction

- **Auth**: `options.Sigv4`
- **Signature**: `ApplyPendingMaintenanceAction(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ApplyPendingMaintenanceActionError>> ApplyPendingMaintenanceActionAsResult(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ApplyPendingMaintenanceActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApplyPendingMaintenanceActionRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ApplyPendingMaintenanceActionRequest.cs` |
| `XAmzTargetApplyPendingMaintenanceAction` | `src/AmazonDms/Models/Enums/XAmzTargetApplyPendingMaintenanceAction.cs` |
| `ApplyPendingMaintenanceActionError` | `src/AmazonDms/Errors/ApplyPendingMaintenanceActionError.cs` |

### BatchStartRecommendations

- **Auth**: `options.Sigv4`
- **Signature**: `BatchStartRecommendations(BatchStartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchStartRecommendationsError>> BatchStartRecommendationsAsResult(BatchStartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchStartRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchStartRecommendationsOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/BatchStartRecommendationsOperationRequest.cs` |
| `XAmzTargetBatchStartRecommendations` | `src/AmazonDms/Models/Enums/XAmzTargetBatchStartRecommendations.cs` |
| `BatchStartRecommendationsError` | `src/AmazonDms/Errors/BatchStartRecommendationsError.cs` |

### CancelReplicationTaskAssessmentRun

- **Auth**: `options.Sigv4`
- **Signature**: `CancelReplicationTaskAssessmentRun(CancelReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelReplicationTaskAssessmentRunError>> CancelReplicationTaskAssessmentRunAsResult(CancelReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelReplicationTaskAssessmentRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelReplicationTaskAssessmentRunRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/CancelReplicationTaskAssessmentRunRequest.cs` |
| `XAmzTargetCancelReplicationTaskAssessmentRun` | `src/AmazonDms/Models/Enums/XAmzTargetCancelReplicationTaskAssessmentRun.cs` |
| `CancelReplicationTaskAssessmentRunError` | `src/AmazonDms/Errors/CancelReplicationTaskAssessmentRunError.cs` |

### CreateEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEndpoint(CreateEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateEndpointError>> CreateEndpointAsResult(CreateEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEndpointRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateEndpointRequest.cs` |
| `XAmzTargetCreateEndpoint` | `src/AmazonDms/Models/Enums/XAmzTargetCreateEndpoint.cs` |
| `CreateEndpointError` | `src/AmazonDms/Errors/CreateEndpointError.cs` |

### CreateEventSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventSubscription(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateEventSubscriptionError>> CreateEventSubscriptionAsResult(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEventSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventSubscriptionRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateEventSubscriptionRequest.cs` |
| `XAmzTargetCreateEventSubscription` | `src/AmazonDms/Models/Enums/XAmzTargetCreateEventSubscription.cs` |
| `CreateEventSubscriptionError` | `src/AmazonDms/Errors/CreateEventSubscriptionError.cs` |

### CreateFleetAdvisorCollector

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFleetAdvisorCollector(CreateFleetAdvisorCollectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateFleetAdvisorCollectorError>> CreateFleetAdvisorCollectorAsResult(CreateFleetAdvisorCollectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFleetAdvisorCollectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFleetAdvisorCollectorOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateFleetAdvisorCollectorOperationRequest.cs` |
| `XAmzTargetCreateFleetAdvisorCollector` | `src/AmazonDms/Models/Enums/XAmzTargetCreateFleetAdvisorCollector.cs` |
| `CreateFleetAdvisorCollectorError` | `src/AmazonDms/Errors/CreateFleetAdvisorCollectorError.cs` |

### CreateReplicationInstance

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationInstance(CreateReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateReplicationInstanceError>> CreateReplicationInstanceAsResult(CreateReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationInstanceRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateReplicationInstanceRequest.cs` |
| `XAmzTargetCreateReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetCreateReplicationInstance.cs` |
| `CreateReplicationInstanceError` | `src/AmazonDms/Errors/CreateReplicationInstanceError.cs` |

### CreateReplicationSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationSubnetGroup(CreateReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateReplicationSubnetGroupError>> CreateReplicationSubnetGroupAsResult(CreateReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationSubnetGroupRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateReplicationSubnetGroupRequest.cs` |
| `XAmzTargetCreateReplicationSubnetGroup` | `src/AmazonDms/Models/Enums/XAmzTargetCreateReplicationSubnetGroup.cs` |
| `CreateReplicationSubnetGroupError` | `src/AmazonDms/Errors/CreateReplicationSubnetGroupError.cs` |

### CreateReplicationTask

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationTask(CreateReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateReplicationTaskError>> CreateReplicationTaskAsResult(CreateReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationTaskRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/CreateReplicationTaskRequest.cs` |
| `XAmzTargetCreateReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetCreateReplicationTask.cs` |
| `CreateReplicationTaskError` | `src/AmazonDms/Errors/CreateReplicationTaskError.cs` |

### DeleteCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCertificate(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCertificateError>> DeleteCertificateAsResult(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCertificateRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteCertificateRequest.cs` |
| `XAmzTargetDeleteCertificate` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteCertificate.cs` |
| `DeleteCertificateError` | `src/AmazonDms/Errors/DeleteCertificateError.cs` |

### DeleteConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteConnectionError>> DeleteConnectionAsResult(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectionRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteConnectionRequest.cs` |
| `XAmzTargetDeleteConnection` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteConnection.cs` |
| `DeleteConnectionError` | `src/AmazonDms/Errors/DeleteConnectionError.cs` |

### DeleteEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEndpoint(DeleteEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteEndpointError>> DeleteEndpointAsResult(DeleteEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEndpointRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteEndpointRequest.cs` |
| `XAmzTargetDeleteEndpoint` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteEndpoint.cs` |
| `DeleteEndpointError` | `src/AmazonDms/Errors/DeleteEndpointError.cs` |

### DeleteEventSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventSubscription(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteEventSubscriptionError>> DeleteEventSubscriptionAsResult(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEventSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventSubscriptionRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteEventSubscriptionRequest.cs` |
| `XAmzTargetDeleteEventSubscription` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteEventSubscription.cs` |
| `DeleteEventSubscriptionError` | `src/AmazonDms/Errors/DeleteEventSubscriptionError.cs` |

### DeleteFleetAdvisorCollector

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFleetAdvisorCollector(DeleteFleetAdvisorCollectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteFleetAdvisorCollectorError>> DeleteFleetAdvisorCollectorAsResult(DeleteFleetAdvisorCollectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFleetAdvisorCollectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFleetAdvisorCollectorRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteFleetAdvisorCollectorRequest.cs` |
| `XAmzTargetDeleteFleetAdvisorCollector` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteFleetAdvisorCollector.cs` |
| `DeleteFleetAdvisorCollectorError` | `src/AmazonDms/Errors/DeleteFleetAdvisorCollectorError.cs` |

### DeleteFleetAdvisorDatabases

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFleetAdvisorDatabases(DeleteFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteFleetAdvisorDatabasesError>> DeleteFleetAdvisorDatabasesAsResult(DeleteFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFleetAdvisorDatabasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFleetAdvisorDatabasesOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteFleetAdvisorDatabasesOperationRequest.cs` |
| `XAmzTargetDeleteFleetAdvisorDatabases` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteFleetAdvisorDatabases.cs` |
| `DeleteFleetAdvisorDatabasesError` | `src/AmazonDms/Errors/DeleteFleetAdvisorDatabasesError.cs` |

### DeleteReplicationInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationInstance(DeleteReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationInstanceError>> DeleteReplicationInstanceAsResult(DeleteReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationInstanceRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationInstanceRequest.cs` |
| `XAmzTargetDeleteReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteReplicationInstance.cs` |
| `DeleteReplicationInstanceError` | `src/AmazonDms/Errors/DeleteReplicationInstanceError.cs` |

### DeleteReplicationSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationSubnetGroup(DeleteReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationSubnetGroupError>> DeleteReplicationSubnetGroupAsResult(DeleteReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationSubnetGroupRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationSubnetGroupRequest.cs` |
| `XAmzTargetDeleteReplicationSubnetGroup` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteReplicationSubnetGroup.cs` |
| `DeleteReplicationSubnetGroupError` | `src/AmazonDms/Errors/DeleteReplicationSubnetGroupError.cs` |

### DeleteReplicationTask

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationTask(DeleteReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationTaskError>> DeleteReplicationTaskAsResult(DeleteReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationTaskRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationTaskRequest.cs` |
| `XAmzTargetDeleteReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteReplicationTask.cs` |
| `DeleteReplicationTaskError` | `src/AmazonDms/Errors/DeleteReplicationTaskError.cs` |

### DeleteReplicationTaskAssessmentRun

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationTaskAssessmentRun(DeleteReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationTaskAssessmentRunError>> DeleteReplicationTaskAssessmentRunAsResult(DeleteReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationTaskAssessmentRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationTaskAssessmentRunRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DeleteReplicationTaskAssessmentRunRequest.cs` |
| `XAmzTargetDeleteReplicationTaskAssessmentRun` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteReplicationTaskAssessmentRun.cs` |
| `DeleteReplicationTaskAssessmentRunError` | `src/AmazonDms/Errors/DeleteReplicationTaskAssessmentRunError.cs` |

### DescribeAccountAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountAttributes(DescribeAccountAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeAccountAttributesAsResult(DescribeAccountAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeAccountAttributesRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeAccountAttributesRequest.cs` |
| `XAmzTargetDescribeAccountAttributes` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeAccountAttributes.cs` |

### DescribeApplicableIndividualAssessments

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplicableIndividualAssessments(DescribeApplicableIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeApplicableIndividualAssessmentsError>> DescribeApplicableIndividualAssessmentsAsResult(DescribeApplicableIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeApplicableIndividualAssessmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicableIndividualAssessmentsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeApplicableIndividualAssessmentsRequest.cs` |
| `XAmzTargetDescribeApplicableIndividualAssessments` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeApplicableIndividualAssessments.cs` |
| `DescribeApplicableIndividualAssessmentsError` | `src/AmazonDms/Errors/DescribeApplicableIndividualAssessmentsError.cs` |

### DescribeCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCertificates(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCertificatesError>> DescribeCertificatesAsResult(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCertificatesRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeCertificatesRequest.cs` |
| `XAmzTargetDescribeCertificates` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeCertificates.cs` |
| `DescribeCertificatesError` | `src/AmazonDms/Errors/DescribeCertificatesError.cs` |

### DescribeConnections

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnections(DescribeConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeConnectionsError>> DescribeConnectionsAsResult(DescribeConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectionsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeConnectionsRequest.cs` |
| `XAmzTargetDescribeConnections` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeConnections.cs` |
| `DescribeConnectionsError` | `src/AmazonDms/Errors/DescribeConnectionsError.cs` |

### DescribeEndpointSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpointSettings(DescribeEndpointSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEndpointSettingsAsResult(DescribeEndpointSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEndpointSettingsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEndpointSettingsRequest.cs` |
| `XAmzTargetDescribeEndpointSettings` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEndpointSettings.cs` |

### DescribeEndpointTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpointTypes(DescribeEndpointTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEndpointTypesAsResult(DescribeEndpointTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEndpointTypesRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEndpointTypesRequest.cs` |
| `XAmzTargetDescribeEndpointTypes` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEndpointTypes.cs` |

### DescribeEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpoints(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEndpointsError>> DescribeEndpointsAsResult(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEndpointsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEndpointsRequest.cs` |
| `XAmzTargetDescribeEndpoints` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEndpoints.cs` |
| `DescribeEndpointsError` | `src/AmazonDms/Errors/DescribeEndpointsError.cs` |

### DescribeEventCategories

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventCategories(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEventCategoriesAsResult(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEventCategoriesRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEventCategoriesRequest.cs` |
| `XAmzTargetDescribeEventCategories` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEventCategories.cs` |

### DescribeEventSubscriptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventSubscriptions(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventSubscriptionsError>> DescribeEventSubscriptionsAsResult(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventSubscriptionsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEventSubscriptionsRequest.cs` |
| `XAmzTargetDescribeEventSubscriptions` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEventSubscriptions.cs` |
| `DescribeEventSubscriptionsError` | `src/AmazonDms/Errors/DescribeEventSubscriptionsError.cs` |

### DescribeEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEventsAsResult(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEventsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeEventsRequest.cs` |
| `XAmzTargetDescribeEvents` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEvents.cs` |

### DescribeFleetAdvisorCollectors

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetAdvisorCollectors(DescribeFleetAdvisorCollectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFleetAdvisorCollectorsError>> DescribeFleetAdvisorCollectorsAsResult(DescribeFleetAdvisorCollectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFleetAdvisorCollectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetAdvisorCollectorsOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorCollectorsOperationRequest.cs` |
| `XAmzTargetDescribeFleetAdvisorCollectors` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeFleetAdvisorCollectors.cs` |
| `DescribeFleetAdvisorCollectorsError` | `src/AmazonDms/Errors/DescribeFleetAdvisorCollectorsError.cs` |

### DescribeFleetAdvisorDatabases

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetAdvisorDatabases(DescribeFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFleetAdvisorDatabasesError>> DescribeFleetAdvisorDatabasesAsResult(DescribeFleetAdvisorDatabasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFleetAdvisorDatabasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetAdvisorDatabasesOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorDatabasesOperationRequest.cs` |
| `XAmzTargetDescribeFleetAdvisorDatabases` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeFleetAdvisorDatabases.cs` |
| `DescribeFleetAdvisorDatabasesError` | `src/AmazonDms/Errors/DescribeFleetAdvisorDatabasesError.cs` |

### DescribeFleetAdvisorLsaAnalysis

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetAdvisorLsaAnalysis(DescribeFleetAdvisorLsaAnalysisOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFleetAdvisorLsaAnalysisError>> DescribeFleetAdvisorLsaAnalysisAsResult(DescribeFleetAdvisorLsaAnalysisOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFleetAdvisorLsaAnalysisError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetAdvisorLsaAnalysisOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorLsaAnalysisOperationRequest.cs` |
| `XAmzTargetDescribeFleetAdvisorLsaAnalysis` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeFleetAdvisorLsaAnalysis.cs` |
| `DescribeFleetAdvisorLsaAnalysisError` | `src/AmazonDms/Errors/DescribeFleetAdvisorLsaAnalysisError.cs` |

### DescribeFleetAdvisorSchemaObjectSummary

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetAdvisorSchemaObjectSummary(DescribeFleetAdvisorSchemaObjectSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFleetAdvisorSchemaObjectSummaryError>> DescribeFleetAdvisorSchemaObjectSummaryAsResult(DescribeFleetAdvisorSchemaObjectSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFleetAdvisorSchemaObjectSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetAdvisorSchemaObjectSummaryOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorSchemaObjectSummaryOperationRequest.cs` |
| `XAmzTargetDescribeFleetAdvisorSchemaObjectSummary` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeFleetAdvisorSchemaObjectSummary.cs` |
| `DescribeFleetAdvisorSchemaObjectSummaryError` | `src/AmazonDms/Errors/DescribeFleetAdvisorSchemaObjectSummaryError.cs` |

### DescribeFleetAdvisorSchemas

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetAdvisorSchemas(DescribeFleetAdvisorSchemasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFleetAdvisorSchemasError>> DescribeFleetAdvisorSchemasAsResult(DescribeFleetAdvisorSchemasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFleetAdvisorSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetAdvisorSchemasOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeFleetAdvisorSchemasOperationRequest.cs` |
| `XAmzTargetDescribeFleetAdvisorSchemas` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeFleetAdvisorSchemas.cs` |
| `DescribeFleetAdvisorSchemasError` | `src/AmazonDms/Errors/DescribeFleetAdvisorSchemasError.cs` |

### DescribeOrderableReplicationInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrderableReplicationInstances(DescribeOrderableReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeOrderableReplicationInstancesAsResult(DescribeOrderableReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeOrderableReplicationInstancesRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeOrderableReplicationInstancesRequest.cs` |
| `XAmzTargetDescribeOrderableReplicationInstances` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeOrderableReplicationInstances.cs` |

### DescribePendingMaintenanceActions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePendingMaintenanceActions(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribePendingMaintenanceActionsError>> DescribePendingMaintenanceActionsAsResult(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePendingMaintenanceActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePendingMaintenanceActionsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribePendingMaintenanceActionsRequest.cs` |
| `XAmzTargetDescribePendingMaintenanceActions` | `src/AmazonDms/Models/Enums/XAmzTargetDescribePendingMaintenanceActions.cs` |
| `DescribePendingMaintenanceActionsError` | `src/AmazonDms/Errors/DescribePendingMaintenanceActionsError.cs` |

### DescribeRecommendationLimitations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRecommendationLimitations(DescribeRecommendationLimitationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeRecommendationLimitationsError>> DescribeRecommendationLimitationsAsResult(DescribeRecommendationLimitationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRecommendationLimitationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRecommendationLimitationsOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeRecommendationLimitationsOperationRequest.cs` |
| `XAmzTargetDescribeRecommendationLimitations` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeRecommendationLimitations.cs` |
| `DescribeRecommendationLimitationsError` | `src/AmazonDms/Errors/DescribeRecommendationLimitationsError.cs` |

### DescribeRecommendations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRecommendations(DescribeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeRecommendationsError>> DescribeRecommendationsAsResult(DescribeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRecommendationsOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeRecommendationsOperationRequest.cs` |
| `XAmzTargetDescribeRecommendations` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeRecommendations.cs` |
| `DescribeRecommendationsError` | `src/AmazonDms/Errors/DescribeRecommendationsError.cs` |

### DescribeRefreshSchemasStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRefreshSchemasStatus(DescribeRefreshSchemasStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeRefreshSchemasStatusError>> DescribeRefreshSchemasStatusAsResult(DescribeRefreshSchemasStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRefreshSchemasStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRefreshSchemasStatusRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeRefreshSchemasStatusRequest.cs` |
| `XAmzTargetDescribeRefreshSchemasStatus` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeRefreshSchemasStatus.cs` |
| `DescribeRefreshSchemasStatusError` | `src/AmazonDms/Errors/DescribeRefreshSchemasStatusError.cs` |

### DescribeReplicationInstanceTaskLogs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationInstanceTaskLogs(DescribeReplicationInstanceTaskLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationInstanceTaskLogsError>> DescribeReplicationInstanceTaskLogsAsResult(DescribeReplicationInstanceTaskLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationInstanceTaskLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationInstanceTaskLogsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationInstanceTaskLogsRequest.cs` |
| `XAmzTargetDescribeReplicationInstanceTaskLogs` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationInstanceTaskLogs.cs` |
| `DescribeReplicationInstanceTaskLogsError` | `src/AmazonDms/Errors/DescribeReplicationInstanceTaskLogsError.cs` |

### DescribeReplicationInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationInstances(DescribeReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationInstancesError>> DescribeReplicationInstancesAsResult(DescribeReplicationInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationInstancesRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationInstancesRequest.cs` |
| `XAmzTargetDescribeReplicationInstances` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationInstances.cs` |
| `DescribeReplicationInstancesError` | `src/AmazonDms/Errors/DescribeReplicationInstancesError.cs` |

### DescribeReplicationSubnetGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationSubnetGroups(DescribeReplicationSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationSubnetGroupsError>> DescribeReplicationSubnetGroupsAsResult(DescribeReplicationSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationSubnetGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationSubnetGroupsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationSubnetGroupsRequest.cs` |
| `XAmzTargetDescribeReplicationSubnetGroups` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationSubnetGroups.cs` |
| `DescribeReplicationSubnetGroupsError` | `src/AmazonDms/Errors/DescribeReplicationSubnetGroupsError.cs` |

### DescribeReplicationTaskAssessmentResults

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationTaskAssessmentResults(DescribeReplicationTaskAssessmentResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationTaskAssessmentResultsError>> DescribeReplicationTaskAssessmentResultsAsResult(DescribeReplicationTaskAssessmentResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationTaskAssessmentResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationTaskAssessmentResultsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTaskAssessmentResultsRequest.cs` |
| `XAmzTargetDescribeReplicationTaskAssessmentResults` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationTaskAssessmentResults.cs` |
| `DescribeReplicationTaskAssessmentResultsError` | `src/AmazonDms/Errors/DescribeReplicationTaskAssessmentResultsError.cs` |

### DescribeReplicationTaskAssessmentRuns

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationTaskAssessmentRuns(DescribeReplicationTaskAssessmentRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationTaskAssessmentRunsError>> DescribeReplicationTaskAssessmentRunsAsResult(DescribeReplicationTaskAssessmentRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationTaskAssessmentRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationTaskAssessmentRunsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTaskAssessmentRunsRequest.cs` |
| `XAmzTargetDescribeReplicationTaskAssessmentRuns` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationTaskAssessmentRuns.cs` |
| `DescribeReplicationTaskAssessmentRunsError` | `src/AmazonDms/Errors/DescribeReplicationTaskAssessmentRunsError.cs` |

### DescribeReplicationTaskIndividualAssessments

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationTaskIndividualAssessments(DescribeReplicationTaskIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationTaskIndividualAssessmentsError>> DescribeReplicationTaskIndividualAssessmentsAsResult(DescribeReplicationTaskIndividualAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationTaskIndividualAssessmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationTaskIndividualAssessmentsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTaskIndividualAssessmentsRequest.cs` |
| `XAmzTargetDescribeReplicationTaskIndividualAssessments` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationTaskIndividualAssessments.cs` |
| `DescribeReplicationTaskIndividualAssessmentsError` | `src/AmazonDms/Errors/DescribeReplicationTaskIndividualAssessmentsError.cs` |

### DescribeReplicationTasks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationTasks(DescribeReplicationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationTasksError>> DescribeReplicationTasksAsResult(DescribeReplicationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationTasksRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeReplicationTasksRequest.cs` |
| `XAmzTargetDescribeReplicationTasks` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationTasks.cs` |
| `DescribeReplicationTasksError` | `src/AmazonDms/Errors/DescribeReplicationTasksError.cs` |

### DescribeSchemas

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSchemas(DescribeSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeSchemasError>> DescribeSchemasAsResult(DescribeSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSchemasRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeSchemasRequest.cs` |
| `XAmzTargetDescribeSchemas` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeSchemas.cs` |
| `DescribeSchemasError` | `src/AmazonDms/Errors/DescribeSchemasError.cs` |

### DescribeTableStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTableStatistics(DescribeTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTableStatisticsError>> DescribeTableStatisticsAsResult(DescribeTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTableStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTableStatisticsRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/DescribeTableStatisticsRequest.cs` |
| `XAmzTargetDescribeTableStatistics` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeTableStatistics.cs` |
| `DescribeTableStatisticsError` | `src/AmazonDms/Errors/DescribeTableStatisticsError.cs` |

### ImportCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `ImportCertificate(ImportCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ImportCertificateError>> ImportCertificateAsResult(ImportCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportCertificateRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ImportCertificateRequest.cs` |
| `XAmzTargetImportCertificate` | `src/AmazonDms/Models/Enums/XAmzTargetImportCertificate.cs` |
| `ImportCertificateError` | `src/AmazonDms/Errors/ImportCertificateError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ListTagsForResourceRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonDms/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonDms/Errors/ListTagsForResourceError.cs` |

### ModifyEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyEndpoint(ModifyEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyEndpointError>> ModifyEndpointAsResult(ModifyEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyEndpointRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyEndpointRequest.cs` |
| `XAmzTargetModifyEndpoint` | `src/AmazonDms/Models/Enums/XAmzTargetModifyEndpoint.cs` |
| `ModifyEndpointError` | `src/AmazonDms/Errors/ModifyEndpointError.cs` |

### ModifyEventSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyEventSubscription(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyEventSubscriptionError>> ModifyEventSubscriptionAsResult(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyEventSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyEventSubscriptionRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyEventSubscriptionRequest.cs` |
| `XAmzTargetModifyEventSubscription` | `src/AmazonDms/Models/Enums/XAmzTargetModifyEventSubscription.cs` |
| `ModifyEventSubscriptionError` | `src/AmazonDms/Errors/ModifyEventSubscriptionError.cs` |

### ModifyReplicationInstance

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationInstance(ModifyReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationInstanceError>> ModifyReplicationInstanceAsResult(ModifyReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationInstanceRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyReplicationInstanceRequest.cs` |
| `XAmzTargetModifyReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetModifyReplicationInstance.cs` |
| `ModifyReplicationInstanceError` | `src/AmazonDms/Errors/ModifyReplicationInstanceError.cs` |

### ModifyReplicationSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationSubnetGroup(ModifyReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationSubnetGroupError>> ModifyReplicationSubnetGroupAsResult(ModifyReplicationSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationSubnetGroupRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyReplicationSubnetGroupRequest.cs` |
| `XAmzTargetModifyReplicationSubnetGroup` | `src/AmazonDms/Models/Enums/XAmzTargetModifyReplicationSubnetGroup.cs` |
| `ModifyReplicationSubnetGroupError` | `src/AmazonDms/Errors/ModifyReplicationSubnetGroupError.cs` |

### ModifyReplicationTask

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationTask(ModifyReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationTaskError>> ModifyReplicationTaskAsResult(ModifyReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationTaskRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ModifyReplicationTaskRequest.cs` |
| `XAmzTargetModifyReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetModifyReplicationTask.cs` |
| `ModifyReplicationTaskError` | `src/AmazonDms/Errors/ModifyReplicationTaskError.cs` |

### MoveReplicationTask

- **Auth**: `options.Sigv4`
- **Signature**: `MoveReplicationTask(MoveReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MoveReplicationTaskError>> MoveReplicationTaskAsResult(MoveReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MoveReplicationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MoveReplicationTaskRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/MoveReplicationTaskRequest.cs` |
| `XAmzTargetMoveReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetMoveReplicationTask.cs` |
| `MoveReplicationTaskError` | `src/AmazonDms/Errors/MoveReplicationTaskError.cs` |

### RebootReplicationInstance

- **Auth**: `options.Sigv4`
- **Signature**: `RebootReplicationInstance(RebootReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RebootReplicationInstanceError>> RebootReplicationInstanceAsResult(RebootReplicationInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RebootReplicationInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootReplicationInstanceRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/RebootReplicationInstanceRequest.cs` |
| `XAmzTargetRebootReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetRebootReplicationInstance.cs` |
| `RebootReplicationInstanceError` | `src/AmazonDms/Errors/RebootReplicationInstanceError.cs` |

### RefreshSchemas

- **Auth**: `options.Sigv4`
- **Signature**: `RefreshSchemas(RefreshSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RefreshSchemasError>> RefreshSchemasAsResult(RefreshSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RefreshSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RefreshSchemasRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/RefreshSchemasRequest.cs` |
| `XAmzTargetRefreshSchemas` | `src/AmazonDms/Models/Enums/XAmzTargetRefreshSchemas.cs` |
| `RefreshSchemasError` | `src/AmazonDms/Errors/RefreshSchemasError.cs` |

### ReloadTables

- **Auth**: `options.Sigv4`
- **Signature**: `ReloadTables(ReloadTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ReloadTablesError>> ReloadTablesAsResult(ReloadTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReloadTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReloadTablesRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/ReloadTablesRequest.cs` |
| `XAmzTargetReloadTables` | `src/AmazonDms/Models/Enums/XAmzTargetReloadTables.cs` |
| `ReloadTablesError` | `src/AmazonDms/Errors/ReloadTablesError.cs` |

### RemoveTagsFromResource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsFromResourceError>> RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsFromResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsFromResourceRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/RemoveTagsFromResourceRequest.cs` |
| `XAmzTargetRemoveTagsFromResource` | `src/AmazonDms/Models/Enums/XAmzTargetRemoveTagsFromResource.cs` |
| `RemoveTagsFromResourceError` | `src/AmazonDms/Errors/RemoveTagsFromResourceError.cs` |

### RunFleetAdvisorLsaAnalysis

- **Auth**: `options.Sigv4`
- **Signature**: `RunFleetAdvisorLsaAnalysis(RunFleetAdvisorLsaAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RunFleetAdvisorLsaAnalysisError>> RunFleetAdvisorLsaAnalysisAsResult(RunFleetAdvisorLsaAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RunFleetAdvisorLsaAnalysisError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RunFleetAdvisorLsaAnalysisRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/RunFleetAdvisorLsaAnalysisRequest.cs` |
| `XAmzTargetRunFleetAdvisorLsaAnalysis` | `src/AmazonDms/Models/Enums/XAmzTargetRunFleetAdvisorLsaAnalysis.cs` |
| `RunFleetAdvisorLsaAnalysisError` | `src/AmazonDms/Errors/RunFleetAdvisorLsaAnalysisError.cs` |

### StartRecommendations

- **Auth**: `options.Sigv4`
- **Signature**: `StartRecommendations(StartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartRecommendationsError>> StartRecommendationsAsResult(StartRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartRecommendationsOperationRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/StartRecommendationsOperationRequest.cs` |
| `XAmzTargetStartRecommendations` | `src/AmazonDms/Models/Enums/XAmzTargetStartRecommendations.cs` |
| `StartRecommendationsError` | `src/AmazonDms/Errors/StartRecommendationsError.cs` |

### StartReplicationTask

- **Auth**: `options.Sigv4`
- **Signature**: `StartReplicationTask(StartReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartReplicationTaskError>> StartReplicationTaskAsResult(StartReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReplicationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReplicationTaskRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/StartReplicationTaskRequest.cs` |
| `XAmzTargetStartReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetStartReplicationTask.cs` |
| `StartReplicationTaskError` | `src/AmazonDms/Errors/StartReplicationTaskError.cs` |

### StartReplicationTaskAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `StartReplicationTaskAssessment(StartReplicationTaskAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartReplicationTaskAssessmentError>> StartReplicationTaskAssessmentAsResult(StartReplicationTaskAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReplicationTaskAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReplicationTaskAssessmentRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/StartReplicationTaskAssessmentRequest.cs` |
| `XAmzTargetStartReplicationTaskAssessment` | `src/AmazonDms/Models/Enums/XAmzTargetStartReplicationTaskAssessment.cs` |
| `StartReplicationTaskAssessmentError` | `src/AmazonDms/Errors/StartReplicationTaskAssessmentError.cs` |

### StartReplicationTaskAssessmentRun

- **Auth**: `options.Sigv4`
- **Signature**: `StartReplicationTaskAssessmentRun(StartReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartReplicationTaskAssessmentRunError>> StartReplicationTaskAssessmentRunAsResult(StartReplicationTaskAssessmentRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReplicationTaskAssessmentRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReplicationTaskAssessmentRunRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/StartReplicationTaskAssessmentRunRequest.cs` |
| `XAmzTargetStartReplicationTaskAssessmentRun` | `src/AmazonDms/Models/Enums/XAmzTargetStartReplicationTaskAssessmentRun.cs` |
| `StartReplicationTaskAssessmentRunError` | `src/AmazonDms/Errors/StartReplicationTaskAssessmentRunError.cs` |

### StopReplicationTask

- **Auth**: `options.Sigv4`
- **Signature**: `StopReplicationTask(StopReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopReplicationTaskError>> StopReplicationTaskAsResult(StopReplicationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopReplicationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopReplicationTaskRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/StopReplicationTaskRequest.cs` |
| `XAmzTargetStopReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetStopReplicationTask.cs` |
| `StopReplicationTaskError` | `src/AmazonDms/Errors/StopReplicationTaskError.cs` |

### TestConnection

- **Auth**: `options.Sigv4`
- **Signature**: `TestConnection(TestConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TestConnectionError>> TestConnectionAsResult(TestConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestConnectionRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/TestConnectionRequest.cs` |
| `XAmzTargetTestConnection` | `src/AmazonDms/Models/Enums/XAmzTargetTestConnection.cs` |
| `TestConnectionError` | `src/AmazonDms/Errors/TestConnectionError.cs` |

### UpdateSubscriptionsToEventBridge

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSubscriptionsToEventBridge(UpdateSubscriptionsToEventBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateSubscriptionsToEventBridgeError>> UpdateSubscriptionsToEventBridgeAsResult(UpdateSubscriptionsToEventBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSubscriptionsToEventBridgeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionsToEventBridgeRequest` | `src/AmazonDms/Requests/AwsDatabaseMigrationService/UpdateSubscriptionsToEventBridgeRequest.cs` |
| `XAmzTargetUpdateSubscriptionsToEventBridge` | `src/AmazonDms/Models/Enums/XAmzTargetUpdateSubscriptionsToEventBridge.cs` |
| `UpdateSubscriptionsToEventBridgeError` | `src/AmazonDms/Errors/UpdateSubscriptionsToEventBridgeError.cs` |

