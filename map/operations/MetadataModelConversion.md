<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetadataModelConversion — operations

Accessor: `client.MetadataModelConversion` · Source: `src/AmazonDms/Api/MetadataModelConversion.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelMetadataModelConversion

- **Auth**: `options.Sigv4`
- **Signature**: `CancelMetadataModelConversion(CancelMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelMetadataModelConversionError>> CancelMetadataModelConversionAsResult(CancelMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelMetadataModelConversionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelMetadataModelConversionRequest` | `src/AmazonDms/Requests/MetadataModelConversion/CancelMetadataModelConversionRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi.cs` |
| `CancelMetadataModelConversionError` | `src/AmazonDms/Errors/CancelMetadataModelConversionError.cs` |

### DescribeMetadataModelConversions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModelConversions(DescribeMetadataModelConversionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelConversionsError>> DescribeMetadataModelConversionsAsResult(DescribeMetadataModelConversionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelConversionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelConversionsRequest` | `src/AmazonDms/Requests/MetadataModelConversion/DescribeMetadataModelConversionsRequest.cs` |
| `XAmzTargetDescribeMetadataModelConversions` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMetadataModelConversions.cs` |
| `DescribeMetadataModelConversionsError` | `src/AmazonDms/Errors/DescribeMetadataModelConversionsError.cs` |

### StartMetadataModelConversion

- **Auth**: `options.Sigv4`
- **Signature**: `StartMetadataModelConversion(StartMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMetadataModelConversionError>> StartMetadataModelConversionAsResult(StartMetadataModelConversionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMetadataModelConversionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetadataModelConversionRequest` | `src/AmazonDms/Requests/MetadataModelConversion/StartMetadataModelConversionRequest.cs` |
| `XAmzTargetStartMetadataModelConversion` | `src/AmazonDms/Models/Enums/XAmzTargetStartMetadataModelConversion.cs` |
| `StartMetadataModelConversionError` | `src/AmazonDms/Errors/StartMetadataModelConversionError.cs` |

