<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDms/Api/Operations.cs` · 20 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeConversionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConversionConfiguration(DescribeConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeConversionConfigurationError>> DescribeConversionConfigurationAsResult(DescribeConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConversionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConversionConfigurationRequest` | `src/AmazonDms/Requests/Operations/DescribeConversionConfigurationRequest.cs` |
| `XAmzTargetDescribeConversionConfiguration` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeConversionConfiguration.cs` |
| `DescribeConversionConfigurationError` | `src/AmazonDms/Errors/DescribeConversionConfigurationError.cs` |

### DescribeEngineVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEngineVersions(DescribeEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEngineVersionsAsResult(DescribeEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEngineVersionsRequest` | `src/AmazonDms/Requests/Operations/DescribeEngineVersionsRequest.cs` |
| `XAmzTargetDescribeEngineVersions` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeEngineVersions.cs` |

### DescribeExtensionPackAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExtensionPackAssociations(DescribeExtensionPackAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeExtensionPackAssociationsAsResult(DescribeExtensionPackAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeExtensionPackAssociationsRequest` | `src/AmazonDms/Requests/Operations/DescribeExtensionPackAssociationsRequest.cs` |
| `XAmzTargetDescribeExtensionPackAssociations` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeExtensionPackAssociations.cs` |

### DescribeMetadataModel

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModel(DescribeMetadataModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelError>> DescribeMetadataModelAsResult(DescribeMetadataModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelRequest` | `src/AmazonDms/Requests/Operations/DescribeMetadataModelRequest.cs` |
| `XAmzTargetDescribeMetadataModel` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMetadataModel.cs` |
| `DescribeMetadataModelError` | `src/AmazonDms/Errors/DescribeMetadataModelError.cs` |

### DescribeMetadataModelChildren

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModelChildren(DescribeMetadataModelChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelChildrenError>> DescribeMetadataModelChildrenAsResult(DescribeMetadataModelChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelChildrenRequest` | `src/AmazonDms/Requests/Operations/DescribeMetadataModelChildrenRequest.cs` |
| `XAmzTargetDescribeMetadataModelChildren` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMetadataModelChildren.cs` |
| `DescribeMetadataModelChildrenError` | `src/AmazonDms/Errors/DescribeMetadataModelChildrenError.cs` |

### DescribeMetadataModelExportsAsScript

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModelExportsAsScript(DescribeMetadataModelExportsAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelExportsAsScriptError>> DescribeMetadataModelExportsAsScriptAsResult(DescribeMetadataModelExportsAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelExportsAsScriptError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelExportsAsScriptRequest` | `src/AmazonDms/Requests/Operations/DescribeMetadataModelExportsAsScriptRequest.cs` |
| `XAmzTargetDescribeMetadataModelExportsAsScript` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMetadataModelExportsAsScript.cs` |
| `DescribeMetadataModelExportsAsScriptError` | `src/AmazonDms/Errors/DescribeMetadataModelExportsAsScriptError.cs` |

### DescribeMetadataModelExportsToTarget

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModelExportsToTarget(DescribeMetadataModelExportsToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelExportsToTargetError>> DescribeMetadataModelExportsToTargetAsResult(DescribeMetadataModelExportsToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelExportsToTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelExportsToTargetRequest` | `src/AmazonDms/Requests/Operations/DescribeMetadataModelExportsToTargetRequest.cs` |
| `XAmzTargetDescribeMetadataModelExportsToTarget` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMetadataModelExportsToTarget.cs` |
| `DescribeMetadataModelExportsToTargetError` | `src/AmazonDms/Errors/DescribeMetadataModelExportsToTargetError.cs` |

### DescribeMetadataModelImports

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetadataModelImports(DescribeMetadataModelImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetadataModelImportsError>> DescribeMetadataModelImportsAsResult(DescribeMetadataModelImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetadataModelImportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetadataModelImportsRequest` | `src/AmazonDms/Requests/Operations/DescribeMetadataModelImportsRequest.cs` |
| `XAmzTargetDescribeMetadataModelImports` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeMetadataModelImports.cs` |
| `DescribeMetadataModelImportsError` | `src/AmazonDms/Errors/DescribeMetadataModelImportsError.cs` |

### DescribeReplicationTableStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationTableStatistics(DescribeReplicationTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationTableStatisticsError>> DescribeReplicationTableStatisticsAsResult(DescribeReplicationTableStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationTableStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationTableStatisticsRequest` | `src/AmazonDms/Requests/Operations/DescribeReplicationTableStatisticsRequest.cs` |
| `XAmzTargetDescribeReplicationTableStatistics` | `src/AmazonDms/Models/Enums/XAmzTargetDescribeReplicationTableStatistics.cs` |
| `DescribeReplicationTableStatisticsError` | `src/AmazonDms/Errors/DescribeReplicationTableStatisticsError.cs` |

### GetTargetSelectionRules

- **Auth**: `options.Sigv4`
- **Signature**: `GetTargetSelectionRules(GetTargetSelectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetTargetSelectionRulesError>> GetTargetSelectionRulesAsResult(GetTargetSelectionRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTargetSelectionRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTargetSelectionRulesRequest` | `src/AmazonDms/Requests/Operations/GetTargetSelectionRulesRequest.cs` |
| `XAmzTargetGetTargetSelectionRules` | `src/AmazonDms/Models/Enums/XAmzTargetGetTargetSelectionRules.cs` |
| `GetTargetSelectionRulesError` | `src/AmazonDms/Errors/GetTargetSelectionRulesError.cs` |

### ModifyConversionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyConversionConfiguration(ModifyConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyConversionConfigurationError>> ModifyConversionConfigurationAsResult(ModifyConversionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyConversionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyConversionConfigurationRequest` | `src/AmazonDms/Requests/Operations/ModifyConversionConfigurationRequest.cs` |
| `XAmzTargetModifyConversionConfiguration` | `src/AmazonDms/Models/Enums/XAmzTargetModifyConversionConfiguration.cs` |
| `ModifyConversionConfigurationError` | `src/AmazonDms/Errors/ModifyConversionConfigurationError.cs` |

### MoveReplicationTask2

- **Auth**: `options.Sigv4`
- **Signature**: `MoveReplicationTask2(MoveReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, MoveReplicationTask2Error>> MoveReplicationTask2AsResult(MoveReplicationTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MoveReplicationTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MoveReplicationTask2Request` | `src/AmazonDms/Requests/Operations/MoveReplicationTask2Request.cs` |
| `XAmzTargetMoveReplicationTask` | `src/AmazonDms/Models/Enums/XAmzTargetMoveReplicationTask.cs` |
| `MoveReplicationTask2Error` | `src/AmazonDms/Errors/MoveReplicationTask2Error.cs` |

### RebootReplicationInstance2

- **Auth**: `options.Sigv4`
- **Signature**: `RebootReplicationInstance2(RebootReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RebootReplicationInstance2Error>> RebootReplicationInstance2AsResult(RebootReplicationInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RebootReplicationInstance2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootReplicationInstance2Request` | `src/AmazonDms/Requests/Operations/RebootReplicationInstance2Request.cs` |
| `XAmzTargetRebootReplicationInstance` | `src/AmazonDms/Models/Enums/XAmzTargetRebootReplicationInstance.cs` |
| `RebootReplicationInstance2Error` | `src/AmazonDms/Errors/RebootReplicationInstance2Error.cs` |

### RefreshSchemas2

- **Auth**: `options.Sigv4`
- **Signature**: `RefreshSchemas2(RefreshSchemas2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RefreshSchemas2Error>> RefreshSchemas2AsResult(RefreshSchemas2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RefreshSchemas2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RefreshSchemas2Request` | `src/AmazonDms/Requests/Operations/RefreshSchemas2Request.cs` |
| `XAmzTargetRefreshSchemas` | `src/AmazonDms/Models/Enums/XAmzTargetRefreshSchemas.cs` |
| `RefreshSchemas2Error` | `src/AmazonDms/Errors/RefreshSchemas2Error.cs` |

### ReloadReplicationTables

- **Auth**: `options.Sigv4`
- **Signature**: `ReloadReplicationTables(ReloadReplicationTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ReloadReplicationTablesError>> ReloadReplicationTablesAsResult(ReloadReplicationTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReloadReplicationTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReloadReplicationTablesRequest` | `src/AmazonDms/Requests/Operations/ReloadReplicationTablesRequest.cs` |
| `XAmzTargetReloadReplicationTables` | `src/AmazonDms/Models/Enums/XAmzTargetReloadReplicationTables.cs` |
| `ReloadReplicationTablesError` | `src/AmazonDms/Errors/ReloadReplicationTablesError.cs` |

### ReloadTables2

- **Auth**: `options.Sigv4`
- **Signature**: `ReloadTables2(ReloadTables2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ReloadTables2Error>> ReloadTables2AsResult(ReloadTables2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReloadTables2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReloadTables2Request` | `src/AmazonDms/Requests/Operations/ReloadTables2Request.cs` |
| `XAmzTargetReloadTables` | `src/AmazonDms/Models/Enums/XAmzTargetReloadTables.cs` |
| `ReloadTables2Error` | `src/AmazonDms/Errors/ReloadTables2Error.cs` |

### StartExtensionPackAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `StartExtensionPackAssociation(StartExtensionPackAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartExtensionPackAssociationError>> StartExtensionPackAssociationAsResult(StartExtensionPackAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartExtensionPackAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartExtensionPackAssociationRequest` | `src/AmazonDms/Requests/Operations/StartExtensionPackAssociationRequest.cs` |
| `XAmzTargetStartExtensionPackAssociation` | `src/AmazonDms/Models/Enums/XAmzTargetStartExtensionPackAssociation.cs` |
| `StartExtensionPackAssociationError` | `src/AmazonDms/Errors/StartExtensionPackAssociationError.cs` |

### StartMetadataModelExportAsScript

- **Auth**: `options.Sigv4`
- **Signature**: `StartMetadataModelExportAsScript(StartMetadataModelExportAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMetadataModelExportAsScriptError>> StartMetadataModelExportAsScriptAsResult(StartMetadataModelExportAsScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMetadataModelExportAsScriptError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetadataModelExportAsScriptRequest` | `src/AmazonDms/Requests/Operations/StartMetadataModelExportAsScriptRequest.cs` |
| `XAmzTargetStartMetadataModelExportAsScript` | `src/AmazonDms/Models/Enums/XAmzTargetStartMetadataModelExportAsScript.cs` |
| `StartMetadataModelExportAsScriptError` | `src/AmazonDms/Errors/StartMetadataModelExportAsScriptError.cs` |

### StartMetadataModelExportToTarget

- **Auth**: `options.Sigv4`
- **Signature**: `StartMetadataModelExportToTarget(StartMetadataModelExportToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMetadataModelExportToTargetError>> StartMetadataModelExportToTargetAsResult(StartMetadataModelExportToTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMetadataModelExportToTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetadataModelExportToTargetRequest` | `src/AmazonDms/Requests/Operations/StartMetadataModelExportToTargetRequest.cs` |
| `XAmzTargetStartMetadataModelExportToTarget` | `src/AmazonDms/Models/Enums/XAmzTargetStartMetadataModelExportToTarget.cs` |
| `StartMetadataModelExportToTargetError` | `src/AmazonDms/Errors/StartMetadataModelExportToTargetError.cs` |

### StartMetadataModelImport

- **Auth**: `options.Sigv4`
- **Signature**: `StartMetadataModelImport(StartMetadataModelImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMetadataModelImportError>> StartMetadataModelImportAsResult(StartMetadataModelImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMetadataModelImportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetadataModelImportRequest` | `src/AmazonDms/Requests/Operations/StartMetadataModelImportRequest.cs` |
| `XAmzTargetStartMetadataModelImport` | `src/AmazonDms/Models/Enums/XAmzTargetStartMetadataModelImport.cs` |
| `StartMetadataModelImportError` | `src/AmazonDms/Errors/StartMetadataModelImportError.cs` |

