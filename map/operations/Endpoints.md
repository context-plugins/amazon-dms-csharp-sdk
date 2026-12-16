<!-- Generated file — do not edit; regenerated with the SDK. -->

# Endpoints — operations

Accessor: `client.Endpoints` · Source: `src/AmazonDms/Api/Endpoints.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEndpoint2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEndpoint2(CreateEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateEndpoint2Error>> CreateEndpoint2AsResult(CreateEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEndpoint2Request` | `src/AmazonDms/Requests/Endpoints/CreateEndpoint2Request.cs` |
| `XAmzTargetCreateEndpoint` | `src/AmazonDms/Models/Enums/XAmzTargetCreateEndpoint.cs` |
| `CreateEndpoint2Error` | `src/AmazonDms/Errors/CreateEndpoint2Error.cs` |

### DeleteEndpoint2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEndpoint2(DeleteEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteEndpoint2Error>> DeleteEndpoint2AsResult(DeleteEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEndpoint2Request` | `src/AmazonDms/Requests/Endpoints/DeleteEndpoint2Request.cs` |
| `XAmzTargetDeleteEndpoint` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteEndpoint.cs` |
| `DeleteEndpoint2Error` | `src/AmazonDms/Errors/DeleteEndpoint2Error.cs` |

### DescribeEndpoints2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpoints2(DescribeEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEndpoints2Error>> DescribeEndpoints2AsResult(DescribeEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEndpoints2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEndpoints2Request` | `src/AmazonDms/Requests/Endpoints/DescribeEndpoints2Request.cs` |
| `XAmzTargetDescribeEndpoints` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEndpoints.cs` |
| `DescribeEndpoints2Error` | `src/AmazonDms/Errors/DescribeEndpoints2Error.cs` |

### ModifyEndpoint2

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyEndpoint2(ModifyEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyEndpoint2Error>> ModifyEndpoint2AsResult(ModifyEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyEndpoint2Request` | `src/AmazonDms/Requests/Endpoints/ModifyEndpoint2Request.cs` |
| `XAmzTargetModifyEndpoint` | `src/AmazonDms/Models/Enums/XAmzTargetModifyEndpoint.cs` |
| `ModifyEndpoint2Error` | `src/AmazonDms/Errors/ModifyEndpoint2Error.cs` |

