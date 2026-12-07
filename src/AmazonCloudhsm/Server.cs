using AmazonCloudhsm.Core.Models;
using AmazonCloudhsm.Servers;

namespace AmazonCloudhsm;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonCloudHsmHapgApi(string path) =>
        _options.DefaultAmazonCloudHsmHapgApi.Resolve(_environment, path);
}
