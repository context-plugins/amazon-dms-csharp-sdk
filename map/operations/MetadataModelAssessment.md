<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetadataModelAssessment — operations

Accessor: `client.MetadataModelAssessment` · Source: `src/AmazonDms/Api/MetadataModelAssessment.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeMetadataModelAssessments

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModelAssessments(DescribeMetadataModelAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelAssessmentsError>> DescribeMetadataModelAssessmentsAsResult(DescribeMetadataModelAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelAssessmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelAssessmentsRequest` | `src/AmazonDms/Requests/MetadataModelAssessment/DescribeMetadataModelAssessmentsRequest.cs` |
| `XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi` | `src/AmazonDms/Models/Enums/XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi.cs` |
| `DescribeMetadataModelAssessmentsError` | `src/AmazonDms/Errors/DescribeMetadataModelAssessmentsError.cs` |

### ExportMetadataModelAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `ExportMetadataModelAssessment(ExportMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ExportMetadataModelAssessmentError>> ExportMetadataModelAssessmentAsResult(ExportMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExportMetadataModelAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportMetadataModelAssessmentRequest` | `src/AmazonDms/Requests/MetadataModelAssessment/ExportMetadataModelAssessmentRequest.cs` |
| `XAmzTargetExportMetadataModelAssessment` | `src/AmazonDms/Models/Enums/XAmzTargetExportMetadataModelAssessment.cs` |
| `ExportMetadataModelAssessmentError` | `src/AmazonDms/Errors/ExportMetadataModelAssessmentError.cs` |

### StartMetadataModelAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `StartMetadataModelAssessment(StartMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMetadataModelAssessmentError>> StartMetadataModelAssessmentAsResult(StartMetadataModelAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMetadataModelAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetadataModelAssessmentRequest` | `src/AmazonDms/Requests/MetadataModelAssessment/StartMetadataModelAssessmentRequest.cs` |
| `XAmzTargetStartMetadataModelAssessment` | `src/AmazonDms/Models/Enums/XAmzTargetStartMetadataModelAssessment.cs` |
| `StartMetadataModelAssessmentError` | `src/AmazonDms/Errors/StartMetadataModelAssessmentError.cs` |

