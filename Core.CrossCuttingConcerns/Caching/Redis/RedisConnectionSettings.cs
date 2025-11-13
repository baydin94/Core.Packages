namespace Core.CrossCuttingConcerns.Caching.Redis;

public class RedisConnectionSettings
{
    public string Host { get; set; }
    public int Port { get; set; }
    public string? Password { get; set; }
    public bool AbortOnConnectFail { get; set; }
    public int ConnectRetry { get; set; } 
    public int ConnectTimeout { get; set; } 
    public int KeepAlive { get; set; } 
}
