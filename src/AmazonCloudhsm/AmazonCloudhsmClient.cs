using System.Net.Http;
using AmazonCloudhsm.Api;
using AmazonCloudhsm.Core;
using AmazonCloudhsm.Core.Configuration;
using AmazonCloudhsm.Core.Logging;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon CloudHSM. 3 operation(s).
/// </summary>
public sealed class AmazonCloudhsmClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCloudhsmClient(HttpClient httpClient, AmazonCloudhsmClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCloudhsmClient/2014-05-30 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2014-05-30"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLOUDHSM_LOG"),
            "AmazonCloudhsmClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public BackupApi BackupApi => field ??= new BackupApi(_rawClient, _server, _auth);

    public ClusterApi ClusterApi => field ??= new ClusterApi(_rawClient, _server, _auth);

    public Hapg Hapg => field ??= new Hapg(_rawClient, _server, _auth);

    public HsmApi HsmApi => field ??= new HsmApi(_rawClient, _server, _auth);

    public LunaClient LunaClient => field ??= new LunaClient(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ResourcePolicy ResourcePolicy => field ??= new ResourcePolicy(_rawClient, _server, _auth);

    public TagApi TagApi => field ??= new TagApi(_rawClient, _server, _auth);
}
