<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataProviderApi — operations

Accessor: `client.DataProviderApi` · Source: `src/AmazonDms/Api/DataProviderApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataProvider

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataProvider(CreateDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDataProviderError>> CreateDataProviderAsResult(CreateDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataProviderRequest` | `src/AmazonDms/Requests/DataProviderApi/CreateDataProviderRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceDataProviderApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceDataProviderApi.cs` |
| `CreateDataProviderError` | `src/AmazonDms/Errors/CreateDataProviderError.cs` |

### DeleteDataProvider

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataProvider(DeleteDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDataProviderError>> DeleteDataProviderAsResult(DeleteDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataProviderRequest` | `src/AmazonDms/Requests/DataProviderApi/DeleteDataProviderRequest.cs` |
| `XAmzTargetDeleteDataProvider` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteDataProvider.cs` |
| `DeleteDataProviderError` | `src/AmazonDms/Errors/DeleteDataProviderError.cs` |

### DescribeDataProviders

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataProviders(DescribeDataProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDataProvidersError>> DescribeDataProvidersAsResult(DescribeDataProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDataProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDataProvidersRequest` | `src/AmazonDms/Requests/DataProviderApi/DescribeDataProvidersRequest.cs` |
| `XAmzTargetDescribeDataProviders` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeDataProviders.cs` |
| `DescribeDataProvidersError` | `src/AmazonDms/Errors/DescribeDataProvidersError.cs` |

### ModifyDataProvider

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDataProvider(ModifyDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDataProviderError>> ModifyDataProviderAsResult(ModifyDataProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDataProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDataProviderRequest` | `src/AmazonDms/Requests/DataProviderApi/ModifyDataProviderRequest.cs` |
| `XAmzTargetModifyDataProvider` | `src/AmazonDms/Models/Enums/XAmzTargetModifyDataProvider.cs` |
| `ModifyDataProviderError` | `src/AmazonDms/Errors/ModifyDataProviderError.cs` |

