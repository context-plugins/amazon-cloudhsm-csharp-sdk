using AmazonCloudhsm.Servers;

namespace AmazonCloudhsm;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonCloudHsmHapgApiOptions DefaultAmazonCloudHsmHapgApi { get; set; } = new();
}
