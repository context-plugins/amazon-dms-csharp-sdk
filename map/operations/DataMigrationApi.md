<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataMigrationApi — operations

Accessor: `client.DataMigrationApi` · Source: `src/AmazonDms/Api/DataMigrationApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataMigration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataMigration(CreateDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDataMigrationError>> CreateDataMigrationAsResult(CreateDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataMigrationRequest` | `src/AmazonDms/Requests/DataMigrationApi/CreateDataMigrationRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi.cs` |
| `CreateDataMigrationError` | `src/AmazonDms/Errors/CreateDataMigrationError.cs` |

### DeleteDataMigration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataMigration(DeleteDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDataMigrationError>> DeleteDataMigrationAsResult(DeleteDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataMigrationRequest` | `src/AmazonDms/Requests/DataMigrationApi/DeleteDataMigrationRequest.cs` |
| `XAmzTargetDeleteDataMigration` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteDataMigration.cs` |
| `DeleteDataMigrationError` | `src/AmazonDms/Errors/DeleteDataMigrationError.cs` |

### DescribeDataMigrations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataMigrations(DescribeDataMigrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDataMigrationsError>> DescribeDataMigrationsAsResult(DescribeDataMigrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDataMigrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDataMigrationsRequest` | `src/AmazonDms/Requests/DataMigrationApi/DescribeDataMigrationsRequest.cs` |
| `XAmzTargetDescribeDataMigrations` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeDataMigrations.cs` |
| `DescribeDataMigrationsError` | `src/AmazonDms/Errors/DescribeDataMigrationsError.cs` |

### ModifyDataMigration

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDataMigration(ModifyDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDataMigrationError>> ModifyDataMigrationAsResult(ModifyDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDataMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDataMigrationRequest` | `src/AmazonDms/Requests/DataMigrationApi/ModifyDataMigrationRequest.cs` |
| `XAmzTargetModifyDataMigration` | `src/AmazonDms/Models/Enums/XAmzTargetModifyDataMigration.cs` |
| `ModifyDataMigrationError` | `src/AmazonDms/Errors/ModifyDataMigrationError.cs` |

### StartDataMigration

- **Auth**: `options.Sigv4`
- **Signature**: `StartDataMigration(StartDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartDataMigrationError>> StartDataMigrationAsResult(StartDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDataMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDataMigrationRequest` | `src/AmazonDms/Requests/DataMigrationApi/StartDataMigrationRequest.cs` |
| `XAmzTargetStartDataMigration` | `src/AmazonDms/Models/Enums/XAmzTargetStartDataMigration.cs` |
| `StartDataMigrationError` | `src/AmazonDms/Errors/StartDataMigrationError.cs` |

### StopDataMigration

- **Auth**: `options.Sigv4`
- **Signature**: `StopDataMigration(StopDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopDataMigrationError>> StopDataMigrationAsResult(StopDataMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDataMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDataMigrationRequest` | `src/AmazonDms/Requests/DataMigrationApi/StopDataMigrationRequest.cs` |
| `XAmzTargetStopDataMigration` | `src/AmazonDms/Models/Enums/XAmzTargetStopDataMigration.cs` |
| `StopDataMigrationError` | `src/AmazonDms/Errors/StopDataMigrationError.cs` |

