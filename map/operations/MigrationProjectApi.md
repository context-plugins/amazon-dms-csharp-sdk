<!-- Generated file — do not edit; regenerated with the SDK. -->

# MigrationProjectApi — operations

Accessor: `client.MigrationProjectApi` · Source: `src/AmazonDms/Api/MigrationProjectApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMigrationProject

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMigrationProject(CreateMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateMigrationProjectError>> CreateMigrationProjectAsResult(CreateMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMigrationProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMigrationProjectRequest` | `src/AmazonDms/Requests/MigrationProjectApi/CreateMigrationProjectRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi.cs` |
| `CreateMigrationProjectError` | `src/AmazonDms/Errors/CreateMigrationProjectError.cs` |

### DeleteMigrationProject

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMigrationProject(DeleteMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteMigrationProjectError>> DeleteMigrationProjectAsResult(DeleteMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMigrationProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMigrationProjectRequest` | `src/AmazonDms/Requests/MigrationProjectApi/DeleteMigrationProjectRequest.cs` |
| `XAmzTargetDeleteMigrationProject` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteMigrationProject.cs` |
| `DeleteMigrationProjectError` | `src/AmazonDms/Errors/DeleteMigrationProjectError.cs` |

### DescribeMigrationProjects

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMigrationProjects(DescribeMigrationProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMigrationProjectsError>> DescribeMigrationProjectsAsResult(DescribeMigrationProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMigrationProjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMigrationProjectsRequest` | `src/AmazonDms/Requests/MigrationProjectApi/DescribeMigrationProjectsRequest.cs` |
| `XAmzTargetDescribeMigrationProjects` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMigrationProjects.cs` |
| `DescribeMigrationProjectsError` | `src/AmazonDms/Errors/DescribeMigrationProjectsError.cs` |

### ModifyMigrationProject

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyMigrationProject(ModifyMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyMigrationProjectError>> ModifyMigrationProjectAsResult(ModifyMigrationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyMigrationProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyMigrationProjectRequest` | `src/AmazonDms/Requests/MigrationProjectApi/ModifyMigrationProjectRequest.cs` |
| `XAmzTargetModifyMigrationProject` | `src/AmazonDms/Models/Enums/XAmzTargetModifyMigrationProject.cs` |
| `ModifyMigrationProjectError` | `src/AmazonDms/Errors/ModifyMigrationProjectError.cs` |

