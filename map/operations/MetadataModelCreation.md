<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetadataModelCreation — operations

Accessor: `client.MetadataModelCreation` · Source: `src/AmazonDms/Api/MetadataModelCreation.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelMetadataModelCreation

- **Auth**: `options.Sigv4`
- **Signature**: `CancelMetadataModelCreation(CancelMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelMetadataModelCreationError>> CancelMetadataModelCreationAsResult(CancelMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelMetadataModelCreationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelMetadataModelCreationRequest` | `src/AmazonDms/Requests/MetadataModelCreation/CancelMetadataModelCreationRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi.cs` |
| `CancelMetadataModelCreationError` | `src/AmazonDms/Errors/CancelMetadataModelCreationError.cs` |

### DescribeMetadataModelCreations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModelCreations(DescribeMetadataModelCreationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelCreationsError>> DescribeMetadataModelCreationsAsResult(DescribeMetadataModelCreationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelCreationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelCreationsRequest` | `src/AmazonDms/Requests/MetadataModelCreation/DescribeMetadataModelCreationsRequest.cs` |
| `XAmzTargetDescribeMetadataModelCreations` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMetadataModelCreations.cs` |
| `DescribeMetadataModelCreationsError` | `src/AmazonDms/Errors/DescribeMetadataModelCreationsError.cs` |

### StartMetadataModelCreation

- **Auth**: `options.Sigv4`
- **Signature**: `StartMetadataModelCreation(StartMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMetadataModelCreationError>> StartMetadataModelCreationAsResult(StartMetadataModelCreationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMetadataModelCreationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetadataModelCreationRequest` | `src/AmazonDms/Requests/MetadataModelCreation/StartMetadataModelCreationRequest.cs` |
| `XAmzTargetStartMetadataModelCreation` | `src/AmazonDms/Models/Enums/XAmzTargetStartMetadataModelCreation.cs` |
| `StartMetadataModelCreationError` | `src/AmazonDms/Errors/StartMetadataModelCreationError.cs` |

