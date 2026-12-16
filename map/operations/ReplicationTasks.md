<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReplicationTasks — operations

Accessor: `client.ReplicationTasks` · Source: `src/AmazonDms/Api/ReplicationTasks.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplicationTask2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationTask2(CreateReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateReplicationTask2Error>> CreateReplicationTask2AsResult(CreateReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationTask2Request` | `src/AmazonDms/Requests/ReplicationTasks/CreateReplicationTask2Request.cs` |
| `XAmzTargetCreateReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetCreateReplicationTask.cs` |
| `CreateReplicationTask2Error` | `src/AmazonDms/Errors/CreateReplicationTask2Error.cs` |

### DeleteReplicationTask2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationTask2(DeleteReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationTask2Error>> DeleteReplicationTask2AsResult(DeleteReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationTask2Request` | `src/AmazonDms/Requests/ReplicationTasks/DeleteReplicationTask2Request.cs` |
| `XAmzTargetDeleteReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteReplicationTask.cs` |
| `DeleteReplicationTask2Error` | `src/AmazonDms/Errors/DeleteReplicationTask2Error.cs` |

### DescribeReplicationTasks2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationTasks2(DescribeReplicationTasks2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationTasks2Error>> DescribeReplicationTasks2AsResult(DescribeReplicationTasks2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationTasks2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationTasks2Request` | `src/AmazonDms/Requests/ReplicationTasks/DescribeReplicationTasks2Request.cs` |
| `XAmzTargetDescribeReplicationTasks` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationTasks.cs` |
| `DescribeReplicationTasks2Error` | `src/AmazonDms/Errors/DescribeReplicationTasks2Error.cs` |

### ModifyReplicationTask2

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationTask2(ModifyReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationTask2Error>> ModifyReplicationTask2AsResult(ModifyReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationTask2Request` | `src/AmazonDms/Requests/ReplicationTasks/ModifyReplicationTask2Request.cs` |
| `XAmzTargetModifyReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetModifyReplicationTask.cs` |
| `ModifyReplicationTask2Error` | `src/AmazonDms/Errors/ModifyReplicationTask2Error.cs` |

### StartReplicationTask2

- **Auth**: `options.Sigv4`
- **Signature**: `StartReplicationTask2(StartReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartReplicationTask2Error>> StartReplicationTask2AsResult(StartReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReplicationTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReplicationTask2Request` | `src/AmazonDms/Requests/ReplicationTasks/StartReplicationTask2Request.cs` |
| `XAmzTargetStartReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetStartReplicationTask.cs` |
| `StartReplicationTask2Error` | `src/AmazonDms/Errors/StartReplicationTask2Error.cs` |

### StopReplicationTask2

- **Auth**: `options.Sigv4`
- **Signature**: `StopReplicationTask2(StopReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopReplicationTask2Error>> StopReplicationTask2AsResult(StopReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopReplicationTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopReplicationTask2Request` | `src/AmazonDms/Requests/ReplicationTasks/StopReplicationTask2Request.cs` |
| `XAmzTargetStopReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetStopReplicationTask.cs` |
| `StopReplicationTask2Error` | `src/AmazonDms/Errors/StopReplicationTask2Error.cs` |

