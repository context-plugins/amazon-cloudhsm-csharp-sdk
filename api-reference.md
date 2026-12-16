# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloudhsmClient](src/AmazonCloudhsm/AmazonCloudhsmClient.cs)

## BackupApi

> Source: [BackupApi](src/AmazonCloudhsm/Api/BackupApi.cs)

<details>
<summary><code>Task DeleteBackup(DeleteBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified CloudHSM backup. A backup can be restored up to 7 days after the DeleteBackup request is made. For more information on restoring a backup, see RestoreBackup. Cross-account use: No. You cannot perform this operation on an CloudHSM backup in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BackupApi.DeleteBackup(new DeleteBackupOperationRequest
    {
        XAmzTarget = XAmzTarget.BaldrApiServiceDeleteBackup,
    });
}
catch (ApiException<DeleteBackupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BackupApi.DeleteBackupAsResult(new DeleteBackupOperationRequest
{
    XAmzTarget = XAmzTarget.BaldrApiServiceDeleteBackup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBackupOperationRequest](src/AmazonCloudhsm/Requests/BackupApi/DeleteBackupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DeleteBackupError](src/AmazonCloudhsm/Errors/DeleteBackupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteBackupError&gt;&gt; DeleteBackupAsResult(DeleteBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeBackups(DescribeBackupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about backups of CloudHSM clusters. Lists either the backups you own or the backups shared with you when the Shared parameter is true. This is a paginated operation, which means that each response might contain only a subset of all the backups. When the response contains only a subset of backups, it includes a NextToken value. Use this value in a subsequent DescribeBackups request to get more backups. When you receive a response with no NextToken (or an empty or null value), that means there are no more backups to get. Cross-account use: Yes. Customers can describe backups in other Amazon Web Services accounts that are shared with them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BackupApi.DescribeBackups(new DescribeBackupsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeBackups.BaldrApiServiceDescribeBackups,
    });
}
catch (ApiException<DescribeBackupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BackupApi.DescribeBackupsAsResult(new DescribeBackupsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeBackups.BaldrApiServiceDescribeBackups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBackupsOperationRequest](src/AmazonCloudhsm/Requests/BackupApi/DescribeBackupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DescribeBackupsError](src/AmazonCloudhsm/Errors/DescribeBackupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeBackupsError&gt;&gt; DescribeBackupsAsResult(DescribeBackupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreBackup(RestoreBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores a specified CloudHSM backup that is in the PENDING_DELETION state. For more information on deleting a backup, see DeleteBackup. Cross-account use: No. You cannot perform this operation on an CloudHSM backup in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BackupApi.RestoreBackup(new RestoreBackupOperationRequest
    {
        XAmzTarget = XAmzTargetRestoreBackup.BaldrApiServiceRestoreBackup,
    });
}
catch (ApiException<RestoreBackupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BackupApi.RestoreBackupAsResult(new RestoreBackupOperationRequest
{
    XAmzTarget = XAmzTargetRestoreBackup.BaldrApiServiceRestoreBackup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreBackupOperationRequest](src/AmazonCloudhsm/Requests/BackupApi/RestoreBackupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[RestoreBackupError](src/AmazonCloudhsm/Errors/RestoreBackupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RestoreBackupError&gt;&gt; RestoreBackupAsResult(RestoreBackupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ClusterApi

> Source: [ClusterApi](src/AmazonCloudhsm/Api/ClusterApi.cs)

<details>
<summary><code>Task CreateCluster(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new CloudHSM cluster. Cross-account use: Yes. To perform this operation with an CloudHSM backup in a different AWS account, specify the full backup ARN in the value of the SourceBackupId parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.CreateCluster(new CreateClusterOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudHsmClusterApi.BaldrApiServiceCreateCluster,
    });
}
catch (ApiException<CreateClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ClusterApi.CreateClusterAsResult(new CreateClusterOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudHsmClusterApi.BaldrApiServiceCreateCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClusterOperationRequest](src/AmazonCloudhsm/Requests/ClusterApi/CreateClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[CreateClusterError](src/AmazonCloudhsm/Errors/CreateClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateClusterError&gt;&gt; CreateClusterAsResult(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCluster(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified CloudHSM cluster. Before you can delete a cluster, you must delete all HSMs in the cluster. To see if the cluster contains any HSMs, use DescribeClusters. To delete an HSM, use DeleteHsm. Cross-account use: No. You cannot perform this operation on an CloudHSM cluster in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.DeleteCluster(new DeleteClusterOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCluster.BaldrApiServiceDeleteCluster,
    });
}
catch (ApiException<DeleteClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ClusterApi.DeleteClusterAsResult(new DeleteClusterOperationRequest
{
    XAmzTarget = XAmzTargetDeleteCluster.BaldrApiServiceDeleteCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterOperationRequest](src/AmazonCloudhsm/Requests/ClusterApi/DeleteClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterError](src/AmazonCloudhsm/Errors/DeleteClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteClusterError&gt;&gt; DeleteClusterAsResult(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeClusters(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about CloudHSM clusters. This is a paginated operation, which means that each response might contain only a subset of all the clusters. When the response contains only a subset of clusters, it includes a NextToken value. Use this value in a subsequent DescribeClusters request to get more clusters. When you receive a response with no NextToken (or an empty or null value), that means there are no more clusters to get. Cross-account use: No. You cannot perform this operation on CloudHSM clusters in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.DescribeClusters(new DescribeClustersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeClusters.BaldrApiServiceDescribeClusters,
    });
}
catch (ApiException<DescribeClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ClusterApi.DescribeClustersAsResult(new DescribeClustersOperationRequest
{
    XAmzTarget = XAmzTargetDescribeClusters.BaldrApiServiceDescribeClusters,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClustersOperationRequest](src/AmazonCloudhsm/Requests/ClusterApi/DescribeClustersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DescribeClustersError](src/AmazonCloudhsm/Errors/DescribeClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeClustersError&gt;&gt; DescribeClustersAsResult(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyCluster(ModifyClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies CloudHSM cluster. Cross-account use: No. You cannot perform this operation on an CloudHSM cluster in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.ModifyCluster(new ModifyClusterOperationRequest
    {
        XAmzTarget = XAmzTargetModifyCluster.BaldrApiServiceModifyCluster,
    });
}
catch (ApiException<ModifyClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ClusterApi.ModifyClusterAsResult(new ModifyClusterOperationRequest
{
    XAmzTarget = XAmzTargetModifyCluster.BaldrApiServiceModifyCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyClusterOperationRequest](src/AmazonCloudhsm/Requests/ClusterApi/ModifyClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ModifyClusterError](src/AmazonCloudhsm/Errors/ModifyClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyClusterError&gt;&gt; ModifyClusterAsResult(ModifyClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hapg

> Source: [Hapg](src/AmazonCloudhsm/Api/Hapg.cs)

<details>
<summary><code>Task CreateHapg(CreateHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Creates a high-availability partition group. A high-availability partition group is a group of partitions that spans multiple physical HSMs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Hapg.CreateHapg(new CreateHapgOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudHsmHapgApi.CloudHsmFrontendServiceCreateHapg,
    });
}
catch (ApiException<CreateHapgError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Hapg.CreateHapgAsResult(new CreateHapgOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudHsmHapgApi.CloudHsmFrontendServiceCreateHapg,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateHapgOperationRequest](src/AmazonCloudhsm/Requests/Hapg/CreateHapgOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[CreateHapgError](src/AmazonCloudhsm/Errors/CreateHapgError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateHapgError&gt;&gt; CreateHapgAsResult(CreateHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteHapg(DeleteHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Deletes a high-availability partition group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Hapg.DeleteHapg(new DeleteHapgOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteHapg.CloudHsmFrontendServiceDeleteHapg,
    });
}
catch (ApiException<DeleteHapgError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Hapg.DeleteHapgAsResult(new DeleteHapgOperationRequest
{
    XAmzTarget = XAmzTargetDeleteHapg.CloudHsmFrontendServiceDeleteHapg,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteHapgOperationRequest](src/AmazonCloudhsm/Requests/Hapg/DeleteHapgOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DeleteHapgError](src/AmazonCloudhsm/Errors/DeleteHapgError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteHapgError&gt;&gt; DeleteHapgAsResult(DeleteHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeHapg(DescribeHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Retrieves information about a high-availability partition group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Hapg.DescribeHapg(new DescribeHapgOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeHapg.CloudHsmFrontendServiceDescribeHapg,
    });
}
catch (ApiException<DescribeHapgError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Hapg.DescribeHapgAsResult(new DescribeHapgOperationRequest
{
    XAmzTarget = XAmzTargetDescribeHapg.CloudHsmFrontendServiceDescribeHapg,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeHapgOperationRequest](src/AmazonCloudhsm/Requests/Hapg/DescribeHapgOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DescribeHapgError](src/AmazonCloudhsm/Errors/DescribeHapgError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeHapgError&gt;&gt; DescribeHapgAsResult(DescribeHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListHapgs(ListHapgsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Lists the high-availability partition groups for the account. This operation supports pagination with the use of the NextToken member. If more results are available, the NextToken member of the response contains a token that you pass in the next call to ListHapgs to retrieve the next set of items.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Hapg.ListHapgs(new ListHapgsOperationRequest
    {
        XAmzTarget = XAmzTargetListHapgs.CloudHsmFrontendServiceListHapgs,
    });
}
catch (ApiException<ListHapgsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Hapg.ListHapgsAsResult(new ListHapgsOperationRequest
{
    XAmzTarget = XAmzTargetListHapgs.CloudHsmFrontendServiceListHapgs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHapgsOperationRequest](src/AmazonCloudhsm/Requests/Hapg/ListHapgsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ListHapgsError](src/AmazonCloudhsm/Errors/ListHapgsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListHapgsError&gt;&gt; ListHapgsAsResult(ListHapgsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyHapg(ModifyHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Modifies an existing high-availability partition group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Hapg.ModifyHapg(new ModifyHapgOperationRequest
    {
        XAmzTarget = XAmzTargetModifyHapg.CloudHsmFrontendServiceModifyHapg,
    });
}
catch (ApiException<ModifyHapgError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Hapg.ModifyHapgAsResult(new ModifyHapgOperationRequest
{
    XAmzTarget = XAmzTargetModifyHapg.CloudHsmFrontendServiceModifyHapg,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyHapgOperationRequest](src/AmazonCloudhsm/Requests/Hapg/ModifyHapgOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ModifyHapgError](src/AmazonCloudhsm/Errors/ModifyHapgError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyHapgError&gt;&gt; ModifyHapgAsResult(ModifyHapgOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HsmApi

> Source: [HsmApi](src/AmazonCloudhsm/Api/HsmApi.cs)

<details>
<summary><code>Task CreateHsm(CreateHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Creates an uninitialized HSM instance. There is an upfront fee charged for each HSM instance that you create with the CreateHsm operation. If you accidentally provision an HSM and want to request a refund, delete the instance using the DeleteHsm operation, go to the AWS Support Center, create a new case, and select Account and Billing Support. It can take up to 20 minutes to create and provision an HSM. You can monitor the status of the HSM with the DescribeHsm operation. The HSM is ready to be initialized when the status changes to RUNNING.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.HsmApi.CreateHsm(new CreateHsmOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudHsmHsmApi.CloudHsmFrontendServiceCreateHsm,
    });
}
catch (ApiException<CreateHsmError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.HsmApi.CreateHsmAsResult(new CreateHsmOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudHsmHsmApi.CloudHsmFrontendServiceCreateHsm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateHsmOperationRequest](src/AmazonCloudhsm/Requests/HsmApi/CreateHsmOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[CreateHsmError](src/AmazonCloudhsm/Errors/CreateHsmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateHsmError&gt;&gt; CreateHsmAsResult(CreateHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteHsm(DeleteHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Deletes an HSM. After completion, this operation cannot be undone and your key material cannot be recovered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.HsmApi.DeleteHsm(new DeleteHsmOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteHsm.CloudHsmFrontendServiceDeleteHsm,
    });
}
catch (ApiException<DeleteHsmError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.HsmApi.DeleteHsmAsResult(new DeleteHsmOperationRequest
{
    XAmzTarget = XAmzTargetDeleteHsm.CloudHsmFrontendServiceDeleteHsm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteHsmOperationRequest](src/AmazonCloudhsm/Requests/HsmApi/DeleteHsmOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DeleteHsmError](src/AmazonCloudhsm/Errors/DeleteHsmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteHsmError&gt;&gt; DeleteHsmAsResult(DeleteHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeHsm(DescribeHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Retrieves information about an HSM. You can identify the HSM by its ARN or its serial number.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.HsmApi.DescribeHsm(new DescribeHsmOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeHsm.CloudHsmFrontendServiceDescribeHsm,
    });
}
catch (ApiException<DescribeHsmError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.HsmApi.DescribeHsmAsResult(new DescribeHsmOperationRequest
{
    XAmzTarget = XAmzTargetDescribeHsm.CloudHsmFrontendServiceDescribeHsm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeHsmOperationRequest](src/AmazonCloudhsm/Requests/HsmApi/DescribeHsmOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DescribeHsmError](src/AmazonCloudhsm/Errors/DescribeHsmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeHsmError&gt;&gt; DescribeHsmAsResult(DescribeHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListHsms(ListHsmsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Retrieves the identifiers of all of the HSMs provisioned for the current customer. This operation supports pagination with the use of the NextToken member. If more results are available, the NextToken member of the response contains a token that you pass in the next call to ListHsms to retrieve the next set of items.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.HsmApi.ListHsms(new ListHsmsOperationRequest
    {
        XAmzTarget = XAmzTargetListHsms.CloudHsmFrontendServiceListHsms,
    });
}
catch (ApiException<ListHsmsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.HsmApi.ListHsmsAsResult(new ListHsmsOperationRequest
{
    XAmzTarget = XAmzTargetListHsms.CloudHsmFrontendServiceListHsms,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHsmsOperationRequest](src/AmazonCloudhsm/Requests/HsmApi/ListHsmsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ListHsmsError](src/AmazonCloudhsm/Errors/ListHsmsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListHsmsError&gt;&gt; ListHsmsAsResult(ListHsmsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyHsm(ModifyHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Modifies an HSM. This operation can result in the HSM being offline for up to 15 minutes while the AWS CloudHSM service is reconfigured. If you are modifying a production HSM, you should ensure that your AWS CloudHSM service is configured for high availability, and consider executing this operation during a maintenance window.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.HsmApi.ModifyHsm(new ModifyHsmOperationRequest
    {
        XAmzTarget = XAmzTargetModifyHsm.CloudHsmFrontendServiceModifyHsm,
    });
}
catch (ApiException<ModifyHsmError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.HsmApi.ModifyHsmAsResult(new ModifyHsmOperationRequest
{
    XAmzTarget = XAmzTargetModifyHsm.CloudHsmFrontendServiceModifyHsm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyHsmOperationRequest](src/AmazonCloudhsm/Requests/HsmApi/ModifyHsmOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ModifyHsmError](src/AmazonCloudhsm/Errors/ModifyHsmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyHsmError&gt;&gt; ModifyHsmAsResult(ModifyHsmOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LunaClient

> Source: [LunaClient](src/AmazonCloudhsm/Api/LunaClient.cs)

<details>
<summary><code>Task CreateLunaClient(CreateLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Creates an HSM client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LunaClient.CreateLunaClient(new CreateLunaClientOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudHsmLunaClientApi.CloudHsmFrontendServiceCreateLunaClient,
    });
}
catch (ApiException<CreateLunaClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LunaClient.CreateLunaClientAsResult(new CreateLunaClientOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudHsmLunaClientApi.CloudHsmFrontendServiceCreateLunaClient,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLunaClientOperationRequest](src/AmazonCloudhsm/Requests/LunaClient/CreateLunaClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[CreateLunaClientError](src/AmazonCloudhsm/Errors/CreateLunaClientError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLunaClientError&gt;&gt; CreateLunaClientAsResult(CreateLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLunaClient(DeleteLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Deletes a client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LunaClient.DeleteLunaClient(new DeleteLunaClientOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLunaClient.CloudHsmFrontendServiceDeleteLunaClient,
    });
}
catch (ApiException<DeleteLunaClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LunaClient.DeleteLunaClientAsResult(new DeleteLunaClientOperationRequest
{
    XAmzTarget = XAmzTargetDeleteLunaClient.CloudHsmFrontendServiceDeleteLunaClient,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLunaClientOperationRequest](src/AmazonCloudhsm/Requests/LunaClient/DeleteLunaClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DeleteLunaClientError](src/AmazonCloudhsm/Errors/DeleteLunaClientError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLunaClientError&gt;&gt; DeleteLunaClientAsResult(DeleteLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLunaClient(DescribeLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Retrieves information about an HSM client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LunaClient.DescribeLunaClient(new DescribeLunaClientOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLunaClient.CloudHsmFrontendServiceDescribeLunaClient,
    });
}
catch (ApiException<DescribeLunaClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LunaClient.DescribeLunaClientAsResult(new DescribeLunaClientOperationRequest
{
    XAmzTarget = XAmzTargetDescribeLunaClient.CloudHsmFrontendServiceDescribeLunaClient,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLunaClientOperationRequest](src/AmazonCloudhsm/Requests/LunaClient/DescribeLunaClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DescribeLunaClientError](src/AmazonCloudhsm/Errors/DescribeLunaClientError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLunaClientError&gt;&gt; DescribeLunaClientAsResult(DescribeLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLunaClients(ListLunaClientsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Lists all of the clients. This operation supports pagination with the use of the NextToken member. If more results are available, the NextToken member of the response contains a token that you pass in the next call to ListLunaClients to retrieve the next set of items.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LunaClient.ListLunaClients(new ListLunaClientsOperationRequest
    {
        XAmzTarget = XAmzTargetListLunaClients.CloudHsmFrontendServiceListLunaClients,
    });
}
catch (ApiException<ListLunaClientsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LunaClient.ListLunaClientsAsResult(new ListLunaClientsOperationRequest
{
    XAmzTarget = XAmzTargetListLunaClients.CloudHsmFrontendServiceListLunaClients,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLunaClientsOperationRequest](src/AmazonCloudhsm/Requests/LunaClient/ListLunaClientsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ListLunaClientsError](src/AmazonCloudhsm/Errors/ListLunaClientsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListLunaClientsError&gt;&gt; ListLunaClientsAsResult(ListLunaClientsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyLunaClient(ModifyLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Modifies the certificate used by the client. This action can potentially start a workflow to install the new certificate on the client's HSMs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LunaClient.ModifyLunaClient(new ModifyLunaClientOperationRequest
    {
        XAmzTarget = XAmzTargetModifyLunaClient.CloudHsmFrontendServiceModifyLunaClient,
    });
}
catch (ApiException<ModifyLunaClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LunaClient.ModifyLunaClientAsResult(new ModifyLunaClientOperationRequest
{
    XAmzTarget = XAmzTargetModifyLunaClient.CloudHsmFrontendServiceModifyLunaClient,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyLunaClientOperationRequest](src/AmazonCloudhsm/Requests/LunaClient/ModifyLunaClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ModifyLunaClientError](src/AmazonCloudhsm/Errors/ModifyLunaClientError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyLunaClientError&gt;&gt; ModifyLunaClientAsResult(ModifyLunaClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloudhsm/Api/Operations.cs)

<details>
<summary><code>Task CopyBackupToRegion(CopyBackupToRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copy an CloudHSM cluster backup to a different region. Cross-account use: No. You cannot perform this operation on an CloudHSM backup in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopyBackupToRegion(new CopyBackupToRegionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudHsmOperationsApi.BaldrApiServiceCopyBackupToRegion,
    });
}
catch (ApiException<CopyBackupToRegionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyBackupToRegionAsResult(new CopyBackupToRegionOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudHsmOperationsApi.BaldrApiServiceCopyBackupToRegion,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyBackupToRegionOperationRequest](src/AmazonCloudhsm/Requests/Operations/CopyBackupToRegionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[CopyBackupToRegionError](src/AmazonCloudhsm/Errors/CopyBackupToRegionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopyBackupToRegionError&gt;&gt; CopyBackupToRegionAsResult(CopyBackupToRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetConfig(GetConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Gets the configuration files necessary to connect to all high availability partition groups the client is associated with.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetConfig(new GetConfigOperationRequest
    {
        XAmzTarget = XAmzTargetGetConfig.CloudHsmFrontendServiceGetConfig,
    });
}
catch (ApiException<GetConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetConfigAsResult(new GetConfigOperationRequest
{
    XAmzTarget = XAmzTargetGetConfig.CloudHsmFrontendServiceGetConfig,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfigOperationRequest](src/AmazonCloudhsm/Requests/Operations/GetConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[GetConfigError](src/AmazonCloudhsm/Errors/GetConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetConfigError&gt;&gt; GetConfigAsResult(GetConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task InitializeCluster(InitializeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Claims an CloudHSM cluster by submitting the cluster certificate issued by your issuing certificate authority (CA) and the CA's root certificate. Before you can claim a cluster, you must sign the cluster's certificate signing request (CSR) with your issuing CA. To get the cluster's CSR, use DescribeClusters. Cross-account use: No. You cannot perform this operation on an CloudHSM cluster in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.InitializeCluster(new InitializeClusterOperationRequest
    {
        XAmzTarget = XAmzTargetInitializeCluster.BaldrApiServiceInitializeCluster,
    });
}
catch (ApiException<InitializeClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.InitializeClusterAsResult(new InitializeClusterOperationRequest
{
    XAmzTarget = XAmzTargetInitializeCluster.BaldrApiServiceInitializeCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitializeClusterOperationRequest](src/AmazonCloudhsm/Requests/Operations/InitializeClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[InitializeClusterError](src/AmazonCloudhsm/Errors/InitializeClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, InitializeClusterError&gt;&gt; InitializeClusterAsResult(InitializeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAvailableZones(ListAvailableZonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Lists the Availability Zones that have available AWS CloudHSM capacity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAvailableZones(new ListAvailableZonesRequest
    {
        XAmzTarget = XAmzTargetListAvailableZones.CloudHsmFrontendServiceListAvailableZones,
    });
}
catch (ApiException<ListAvailableZonesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAvailableZonesAsResult(new ListAvailableZonesRequest
{
    XAmzTarget = XAmzTargetListAvailableZones.CloudHsmFrontendServiceListAvailableZones,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAvailableZonesRequest](src/AmazonCloudhsm/Requests/Operations/ListAvailableZonesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ListAvailableZonesError](src/AmazonCloudhsm/Errors/ListAvailableZonesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAvailableZonesError&gt;&gt; ListAvailableZonesAsResult(ListAvailableZonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyBackupAttributes(ModifyBackupAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies attributes for CloudHSM backup. Cross-account use: No. You cannot perform this operation on an CloudHSM backup in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyBackupAttributes(new ModifyBackupAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetModifyBackupAttributes.BaldrApiServiceModifyBackupAttributes,
    });
}
catch (ApiException<ModifyBackupAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyBackupAttributesAsResult(new ModifyBackupAttributesOperationRequest
{
    XAmzTarget = XAmzTargetModifyBackupAttributes.BaldrApiServiceModifyBackupAttributes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyBackupAttributesOperationRequest](src/AmazonCloudhsm/Requests/Operations/ModifyBackupAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ModifyBackupAttributesError](src/AmazonCloudhsm/Errors/ModifyBackupAttributesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyBackupAttributesError&gt;&gt; ModifyBackupAttributesAsResult(ModifyBackupAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or overwrites one or more tags for the specified CloudHSM cluster. Cross-account use: No. You cannot perform this operation on an CloudHSM resource in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.BaldrApiServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TagResourceAsResult(new TagResourceOperationRequest
{
    XAmzTarget = XAmzTargetTagResource.BaldrApiServiceTagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonCloudhsm/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCloudhsm/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tag or tags from the specified CloudHSM cluster. Cross-account use: No. You cannot perform this operation on an CloudHSM resource in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.BaldrApiServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UntagResourceAsResult(new UntagResourceOperationRequest
{
    XAmzTarget = XAmzTargetUntagResource.BaldrApiServiceUntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonCloudhsm/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCloudhsm/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourcePolicy

> Source: [ResourcePolicy](src/AmazonCloudhsm/Api/ResourcePolicy.cs)

<details>
<summary><code>Task DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an CloudHSM resource policy. Deleting a resource policy will result in the resource being unshared and removed from any RAM resource shares. Deleting the resource policy attached to a backup will not impact any clusters created from that backup. Cross-account use: No. You cannot perform this operation on an CloudHSM resource in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicy.DeleteResourcePolicy(new DeleteResourcePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudHsmResourcePolicyApi.BaldrApiServiceDeleteResourcePolicy,
    });
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicy.DeleteResourcePolicyAsResult(new DeleteResourcePolicyOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudHsmResourcePolicyApi.BaldrApiServiceDeleteResourcePolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyOperationRequest](src/AmazonCloudhsm/Requests/ResourcePolicy/DeleteResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonCloudhsm/Errors/DeleteResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteResourcePolicyError&gt;&gt; DeleteResourcePolicyAsResult(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetResourcePolicy(GetResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource policy document attached to a given resource. Cross-account use: No. You cannot perform this operation on an CloudHSM resource in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicy.GetResourcePolicy(new GetResourcePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetResourcePolicy.BaldrApiServiceGetResourcePolicy,
    });
}
catch (ApiException<GetResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicy.GetResourcePolicyAsResult(new GetResourcePolicyOperationRequest
{
    XAmzTarget = XAmzTargetGetResourcePolicy.BaldrApiServiceGetResourcePolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicyOperationRequest](src/AmazonCloudhsm/Requests/ResourcePolicy/GetResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicyError](src/AmazonCloudhsm/Errors/GetResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetResourcePolicyError&gt;&gt; GetResourcePolicyAsResult(GetResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an CloudHSM resource policy. A resource policy helps you to define the IAM entity (for example, an Amazon Web Services account) that can manage your CloudHSM resources. The following resources support CloudHSM resource policies: Backup - The resource policy allows you to describe the backup and restore a cluster from the backup in another Amazon Web Services account. In order to share a backup, it must be in a 'READY' state and you must own it. While you can share a backup using the CloudHSM PutResourcePolicy operation, we recommend using Resource Access Manager (RAM) instead. Using RAM provides multiple benefits as it creates the policy for you, allows multiple resources to be shared at one time, and increases the discoverability of shared resources. If you use PutResourcePolicy and want consumers to be able to describe the backups you share with them, you must promote the backup to a standard RAM Resource Share using the RAM PromoteResourceShareCreatedFromPolicy API operation. For more information, see Working with shared backups in the CloudHSM User Guide Cross-account use: No. You cannot perform this operation on an CloudHSM resource in a different Amazon Web

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicy.PutResourcePolicy(new PutResourcePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutResourcePolicy.BaldrApiServicePutResourcePolicy,
    });
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicy.PutResourcePolicyAsResult(new PutResourcePolicyOperationRequest
{
    XAmzTarget = XAmzTargetPutResourcePolicy.BaldrApiServicePutResourcePolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyOperationRequest](src/AmazonCloudhsm/Requests/ResourcePolicy/PutResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonCloudhsm/Errors/PutResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutResourcePolicyError&gt;&gt; PutResourcePolicyAsResult(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TagApi

> Source: [TagApi](src/AmazonCloudhsm/Api/TagApi.cs)

<details>
<summary><code>Task AddTagsToResource(AddTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Adds or overwrites one or more tags for the specified AWS CloudHSM resource. Each tag consists of a key and a value. Tag keys must be unique to each resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.AddTagsToResource(new AddTagsToResourceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudHsmTagApi.CloudHsmFrontendServiceAddTagsToResource,
    });
}
catch (ApiException<AddTagsToResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.AddTagsToResourceAsResult(new AddTagsToResourceOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudHsmTagApi.CloudHsmFrontendServiceAddTagsToResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsToResourceOperationRequest](src/AmazonCloudhsm/Requests/TagApi/AddTagsToResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[AddTagsToResourceError](src/AmazonCloudhsm/Errors/AddTagsToResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsToResourceError&gt;&gt; AddTagsToResourceAsResult(AddTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTags(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of tags for the specified CloudHSM cluster. This is a paginated operation, which means that each response might contain only a subset of all the tags. When the response contains only a subset of tags, it includes a NextToken value. Use this value in a subsequent ListTags request to get more tags. When you receive a response with no NextToken (or an empty or null value), that means there are no more tags to get. Cross-account use: No. You cannot perform this operation on an CloudHSM resource in a different Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.ListTags(new ListTagsOperationRequest
    {
        XAmzTarget = XAmzTargetListTags.BaldrApiServiceListTags,
    });
}
catch (ApiException<ListTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.ListTagsAsResult(new ListTagsOperationRequest
{
    XAmzTarget = XAmzTargetListTags.BaldrApiServiceListTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsOperationRequest](src/AmazonCloudhsm/Requests/TagApi/ListTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ListTagsError](src/AmazonCloudhsm/Errors/ListTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsError&gt;&gt; ListTagsAsResult(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Returns a list of all tags for the specified AWS CloudHSM resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.CloudHsmFrontendServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.ListTagsForResourceAsResult(new ListTagsForResourceOperationRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.CloudHsmFrontendServiceListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonCloudhsm/Requests/TagApi/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCloudhsm/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTagsFromResource(RemoveTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is documentation for AWS CloudHSM Classic. For more information, see AWS CloudHSM Classic FAQs, the AWS CloudHSM Classic User Guide, and the AWS CloudHSM Classic API Reference. For information about the current version of AWS CloudHSM, see AWS CloudHSM, the AWS CloudHSM User Guide, and the AWS CloudHSM API Reference. Removes one or more tags from the specified AWS CloudHSM resource. To remove a tag, specify only the tag key to remove (not the value). To overwrite the value for an existing tag, use AddTagsToResource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.RemoveTagsFromResource(new RemoveTagsFromResourceOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveTagsFromResource.CloudHsmFrontendServiceRemoveTagsFromResource,
    });
}
catch (ApiException<RemoveTagsFromResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.RemoveTagsFromResourceAsResult(new RemoveTagsFromResourceOperationRequest
{
    XAmzTarget = XAmzTargetRemoveTagsFromResource.CloudHsmFrontendServiceRemoveTagsFromResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsFromResourceOperationRequest](src/AmazonCloudhsm/Requests/TagApi/RemoveTagsFromResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudhsm/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsFromResourceError](src/AmazonCloudhsm/Errors/RemoveTagsFromResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsFromResourceError&gt;&gt; RemoveTagsFromResourceAsResult(RemoveTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

