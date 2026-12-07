using System;
using System.Text.Json.Serialization;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Models;

public record InitializeClusterRequest
{
    /// <summary>
    /// The identifier (ID) of the cluster that you are claiming. To find the cluster ID, use DescribeClusters.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cluster certificate issued (signed) by your issuing certificate authority (CA). The certificate must be in PEM format and can contain a maximum of 5000 characters.
    /// </summary>
    [JsonPropertyName("SignedCert")]
    public required string SignedCert
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The issuing certificate of the issuing certificate authority (CA) that issued (signed) the cluster certificate. You must use a self-signed certificate. The certificate used to sign the HSM CSR must be directly available, and thus must be the root certificate. The certificate must be in PEM format and can contain a maximum of 5000 characters.
    /// </summary>
    [JsonPropertyName("TrustAnchor")]
    public required string TrustAnchor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
