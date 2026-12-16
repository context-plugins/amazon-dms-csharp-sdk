<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReplicationApi — operations

Accessor: `client.ReplicationApi` · Source: `src/AmazonDms/Api/ReplicationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeReplications

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplications(DescribeReplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationsError>> DescribeReplicationsAsResult(DescribeReplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationsRequest` | `src/AmazonDms/Requests/ReplicationApi/DescribeReplicationsRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceReplicationApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceReplicationApi.cs` |
| `DescribeReplicationsError` | `src/AmazonDms/Errors/DescribeReplicationsError.cs` |

### StartReplication

- **Auth**: `options.Sigv4`
- **Signature**: `StartReplication(StartReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartReplicationError>> StartReplicationAsResult(StartReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReplicationRequest` | `src/AmazonDms/Requests/ReplicationApi/StartReplicationRequest.cs` |
| `XAmzTargetStartReplication` | `src/AmazonDms/Models/Enums/XAmzTargetStartReplication.cs` |
| `StartReplicationError` | `src/AmazonDms/Errors/StartReplicationError.cs` |

### StopReplication

- **Auth**: `options.Sigv4`
- **Signature**: `StopReplication(StopReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopReplicationError>> StopReplicationAsResult(StopReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopReplicationRequest` | `src/AmazonDms/Requests/ReplicationApi/StopReplicationRequest.cs` |
| `XAmzTargetStopReplication` | `src/AmazonDms/Models/Enums/XAmzTargetStopReplication.cs` |
| `StopReplicationError` | `src/AmazonDms/Errors/StopReplicationError.cs` |

