<!-- Generated file — do not edit; regenerated with the SDK. -->

# LunaClient — operations

Accessor: `client.LunaClient` · Source: `src/AmazonCloudhsm/Api/LunaClient.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLunaClient

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateLunaClient(CreateLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLunaClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLunaClientOperationRequest` | `src/AmazonCloudhsm/Requests/LunaClient/CreateLunaClientOperationRequest.cs` |
| `XAmzTargetAmazonCloudHsmLunaClientApi` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetAmazonCloudHsmLunaClientApi.cs` |
| `CreateLunaClientError` | `src/AmazonCloudhsm/Errors/CreateLunaClientError.cs` |

### DeleteLunaClient

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLunaClient(DeleteLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLunaClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLunaClientOperationRequest` | `src/AmazonCloudhsm/Requests/LunaClient/DeleteLunaClientOperationRequest.cs` |
| `XAmzTargetDeleteLunaClient` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDeleteLunaClient.cs` |
| `DeleteLunaClientError` | `src/AmazonCloudhsm/Errors/DeleteLunaClientError.cs` |

### DescribeLunaClient

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLunaClient(DescribeLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLunaClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLunaClientOperationRequest` | `src/AmazonCloudhsm/Requests/LunaClient/DescribeLunaClientOperationRequest.cs` |
| `XAmzTargetDescribeLunaClient` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetDescribeLunaClient.cs` |
| `DescribeLunaClientError` | `src/AmazonCloudhsm/Errors/DescribeLunaClientError.cs` |

### ListLunaClients

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListLunaClients(ListLunaClientsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListLunaClientsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLunaClientsOperationRequest` | `src/AmazonCloudhsm/Requests/LunaClient/ListLunaClientsOperationRequest.cs` |
| `XAmzTargetListLunaClients` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetListLunaClients.cs` |
| `ListLunaClientsError` | `src/AmazonCloudhsm/Errors/ListLunaClientsError.cs` |

### ModifyLunaClient

- **Server group**: `DefaultAmazonCloudHsmHapgApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ModifyLunaClient(ModifyLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ModifyLunaClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyLunaClientOperationRequest` | `src/AmazonCloudhsm/Requests/LunaClient/ModifyLunaClientOperationRequest.cs` |
| `XAmzTargetModifyLunaClient` | `src/AmazonCloudhsm/Models/Enums/XAmzTargetModifyLunaClient.cs` |
| `ModifyLunaClientError` | `src/AmazonCloudhsm/Errors/ModifyLunaClientError.cs` |

