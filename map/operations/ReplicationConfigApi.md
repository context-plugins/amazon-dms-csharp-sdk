<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReplicationConfigApi — operations

Accessor: `client.ReplicationConfigApi` · Source: `src/AmazonDms/Api/ReplicationConfigApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplicationConfig

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationConfig(CreateReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateReplicationConfigError>> CreateReplicationConfigAsResult(CreateReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationConfigRequest` | `src/AmazonDms/Requests/ReplicationConfigApi/CreateReplicationConfigRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi.cs` |
| `CreateReplicationConfigError` | `src/AmazonDms/Errors/CreateReplicationConfigError.cs` |

### DeleteReplicationConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationConfig(DeleteReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationConfigError>> DeleteReplicationConfigAsResult(DeleteReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationConfigRequest` | `src/AmazonDms/Requests/ReplicationConfigApi/DeleteReplicationConfigRequest.cs` |
| `XAmzTargetDeleteReplicationConfig` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteReplicationConfig.cs` |
| `DeleteReplicationConfigError` | `src/AmazonDms/Errors/DeleteReplicationConfigError.cs` |

### DescribeReplicationConfigs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationConfigs(DescribeReplicationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationConfigsError>> DescribeReplicationConfigsAsResult(DescribeReplicationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationConfigsRequest` | `src/AmazonDms/Requests/ReplicationConfigApi/DescribeReplicationConfigsRequest.cs` |
| `XAmzTargetDescribeReplicationConfigs` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationConfigs.cs` |
| `DescribeReplicationConfigsError` | `src/AmazonDms/Errors/DescribeReplicationConfigsError.cs` |

### ModifyReplicationConfig

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationConfig(ModifyReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationConfigError>> ModifyReplicationConfigAsResult(ModifyReplicationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationConfigRequest` | `src/AmazonDms/Requests/ReplicationConfigApi/ModifyReplicationConfigRequest.cs` |
| `XAmzTargetModifyReplicationConfig` | `src/AmazonDms/Models/Enums/XAmzTargetModifyReplicationConfig.cs` |
| `ModifyReplicationConfigError` | `src/AmazonDms/Errors/ModifyReplicationConfigError.cs` |

