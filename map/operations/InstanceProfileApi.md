<!-- Generated file — do not edit; regenerated with the SDK. -->

# InstanceProfileApi — operations

Accessor: `client.InstanceProfileApi` · Source: `src/AmazonDms/Api/InstanceProfileApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInstanceProfile(CreateInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateInstanceProfileError>> CreateInstanceProfileAsResult(CreateInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInstanceProfileRequest` | `src/AmazonDms/Requests/InstanceProfileApi/CreateInstanceProfileRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi.cs` |
| `CreateInstanceProfileError` | `src/AmazonDms/Errors/CreateInstanceProfileError.cs` |

### DeleteInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstanceProfile(DeleteInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteInstanceProfileError>> DeleteInstanceProfileAsResult(DeleteInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstanceProfileRequest` | `src/AmazonDms/Requests/InstanceProfileApi/DeleteInstanceProfileRequest.cs` |
| `XAmzTargetDeleteInstanceProfile` | `src/AmazonDms/Models/Enums/XAmzTargetDeleteInstanceProfile.cs` |
| `DeleteInstanceProfileError` | `src/AmazonDms/Errors/DeleteInstanceProfileError.cs` |

### DescribeInstanceProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceProfiles(DescribeInstanceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeInstanceProfilesError>> DescribeInstanceProfilesAsResult(DescribeInstanceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInstanceProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceProfilesRequest` | `src/AmazonDms/Requests/InstanceProfileApi/DescribeInstanceProfilesRequest.cs` |
| `XAmzTargetDescribeInstanceProfiles` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeInstanceProfiles.cs` |
| `DescribeInstanceProfilesError` | `src/AmazonDms/Errors/DescribeInstanceProfilesError.cs` |

### ModifyInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyInstanceProfile(ModifyInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyInstanceProfileError>> ModifyInstanceProfileAsResult(ModifyInstanceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyInstanceProfileRequest` | `src/AmazonDms/Requests/InstanceProfileApi/ModifyInstanceProfileRequest.cs` |
| `XAmzTargetModifyInstanceProfile` | `src/AmazonDms/Models/Enums/XAmzTargetModifyInstanceProfile.cs` |
| `ModifyInstanceProfileError` | `src/AmazonDms/Errors/ModifyInstanceProfileError.cs` |

