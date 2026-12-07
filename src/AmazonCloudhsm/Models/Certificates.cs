using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record Certificates
{
    /// <summary>
    /// The cluster's certificate signing request (CSR). The CSR exists only when the cluster's state is UNINITIALIZED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterCsr")]
    public string? ClusterCsr { get; init; }

    /// <summary>
    /// The HSM certificate issued (signed) by the HSM hardware.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HsmCertificate")]
    public string? HsmCertificate { get; init; }

    /// <summary>
    /// The HSM hardware certificate issued (signed) by CloudHSM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsHardwareCertificate")]
    public string? AwsHardwareCertificate { get; init; }

    /// <summary>
    /// The HSM hardware certificate issued (signed) by the hardware manufacturer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManufacturerHardwareCertificate")]
    public string? ManufacturerHardwareCertificate { get; init; }

    /// <summary>
    /// The cluster certificate issued (signed) by the issuing certificate authority (CA) of the cluster's owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterCertificate")]
    public string? ClusterCertificate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
