<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReplicationInstances — operations

Accessor: `client.ReplicationInstances` · Source: `src/AmazonDms/Api/ReplicationInstances.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplicationInstance2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationInstance2(CreateReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateReplicationInstance2Error>> CreateReplicationInstance2AsResult(CreateReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationInstance2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationInstance2Request` | `src/AmazonDms/Requests/ReplicationInstances/CreateReplicationInstance2Request.cs` |
| `XAmzTargetCreateReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetCreateReplicationInstance.cs` |
| `CreateReplicationInstance2Error` | `src/AmazonDms/Errors/CreateReplicationInstance2Error.cs` |

### DeleteReplicationInstance2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationInstance2(DeleteReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationInstance2Error>> DeleteReplicationInstance2AsResult(DeleteReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationInstance2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationInstance2Request` | `src/AmazonDms/Requests/ReplicationInstances/DeleteReplicationInstance2Request.cs` |
| `XAmzTargetDeleteReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteReplicationInstance.cs` |
| `DeleteReplicationInstance2Error` | `src/AmazonDms/Errors/DeleteReplicationInstance2Error.cs` |

### DescribeReplicationInstances2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationInstances2(DescribeReplicationInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationInstances2Error>> DescribeReplicationInstances2AsResult(DescribeReplicationInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationInstances2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationInstances2Request` | `src/AmazonDms/Requests/ReplicationInstances/DescribeReplicationInstances2Request.cs` |
| `XAmzTargetDescribeReplicationInstances` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationInstances.cs` |
| `DescribeReplicationInstances2Error` | `src/AmazonDms/Errors/DescribeReplicationInstances2Error.cs` |

### ModifyReplicationInstance2

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationInstance2(ModifyReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationInstance2Error>> ModifyReplicationInstance2AsResult(ModifyReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationInstance2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationInstance2Request` | `src/AmazonDms/Requests/ReplicationInstances/ModifyReplicationInstance2Request.cs` |
| `XAmzTargetModifyReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetModifyReplicationInstance.cs` |
| `ModifyReplicationInstance2Error` | `src/AmazonDms/Errors/ModifyReplicationInstance2Error.cs` |

