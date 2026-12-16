using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record CreateHsmRequest
{
    /// <summary>
    /// The identifier of the subnet in your VPC in which to place the HSM.
    /// </summary>
    [JsonPropertyName("SubnetId")]
    public required string SubnetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The SSH public key to install on the HSM.
    /// </summary>
    [JsonPropertyName("SshKey")]
    public required string SshKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP address to assign to the HSM's ENI. If an IP address is not specified, an IP address will be randomly chosen from the CIDR range of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EniIp")]
    public string? EniIp { get; init; }

    /// <summary>
    /// The ARN of an IAM role to enable the AWS CloudHSM service to allocate an ENI on your behalf.
    /// </summary>
    [JsonPropertyName("IamRoleArn")]
    public required string IamRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external ID from IamRoleArn, if present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalId")]
    public string? ExternalId { get; init; }

    [JsonInclude]
    [JsonPropertyName("SubscriptionType")]
    public string SubscriptionType { get; private init; } = "PRODUCTION";

    /// <summary>
    /// A user-defined token to ensure idempotence. Subsequent calls to this operation with the same token will be ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The IP address for the syslog monitoring server. The AWS CloudHSM service only supports one syslog monitoring server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SyslogIp")]
    public string? SyslogIp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
