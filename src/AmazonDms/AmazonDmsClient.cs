using System.Net.Http;
using AmazonDms.Api;
using AmazonDms.Core;
using AmazonDms.Core.Configuration;
using AmazonDms.Core.Logging;
using AmazonDms.Core.Models;

namespace AmazonDms;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Database Migration Service. 69 operation(s).
/// </summary>
public sealed class AmazonDmsClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDmsClient(HttpClient httpClient, AmazonDmsClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDmsClient/2016-01-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2016-01-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DMS_LOG"),
            "AmazonDmsClient",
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

    public AwsDatabaseMigrationService AwsDatabaseMigrationService =>
        field ??= new AwsDatabaseMigrationService(_rawClient, _server, _auth);

    public DataMigrationApi DataMigrationApi => field ??= new DataMigrationApi(_rawClient, _server, _auth);

    public DataProviderApi DataProviderApi => field ??= new DataProviderApi(_rawClient, _server, _auth);

    public Endpoints Endpoints => field ??= new Endpoints(_rawClient, _server, _auth);

    public InstanceProfileApi InstanceProfileApi => field ??= new InstanceProfileApi(_rawClient, _server, _auth);

    public MetadataModelAssessment MetadataModelAssessment =>
        field ??= new MetadataModelAssessment(_rawClient, _server, _auth);

    public MetadataModelConversion MetadataModelConversion =>
        field ??= new MetadataModelConversion(_rawClient, _server, _auth);

    public MetadataModelCreation MetadataModelCreation =>
        field ??= new MetadataModelCreation(_rawClient, _server, _auth);

    public MigrationProjectApi MigrationProjectApi => field ??= new MigrationProjectApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ReplicationApi ReplicationApi => field ??= new ReplicationApi(_rawClient, _server, _auth);

    public ReplicationConfigApi ReplicationConfigApi => field ??= new ReplicationConfigApi(_rawClient, _server, _auth);

    public ReplicationInstances ReplicationInstances => field ??= new ReplicationInstances(_rawClient, _server, _auth);

    public ReplicationTasks ReplicationTasks => field ??= new ReplicationTasks(_rawClient, _server, _auth);
}
