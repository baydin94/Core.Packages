using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Core.CrossCuttingConcerns.Caching.Redis;

public class RedisService
{
    private readonly RedisConnectionSettings _connectionSettings;
    private readonly RedisPolicySettings _policySettings;
    private readonly Lazy<ConnectionMultiplexer> _lazyConnection;
    public RedisService(IOptions<RedisConnectionSettings> connectionOptions, IOptions<RedisPolicySettings> policyOptions)
    {
        _connectionSettings = connectionOptions.Value;
        _policySettings = policyOptions.Value;

        _lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
        {
            var config = new ConfigurationOptions
            {
                EndPoints = { $"{_connectionSettings.Host}:{_connectionSettings.Port}" },
                AbortOnConnectFail = _connectionSettings.AbortOnConnectFail,
                ConnectRetry = _connectionSettings.ConnectRetry,
                ConnectTimeout = _connectionSettings.ConnectTimeout,
                KeepAlive = _connectionSettings.KeepAlive,
                AllowAdmin = _policySettings.AllowAdmin
            };
            return ConnectionMultiplexer.Connect(config);
        });
    }

    private ConnectionMultiplexer Connection => _lazyConnection.Value;
    public IDatabase GetDb() => Connection.GetDatabase(_policySettings.DefaultDatabase);
    public IServer GetServer() => Connection.GetServer(Connection.GetEndPoints().First());
}
