namespace Core.CrossCuttingConcerns.Caching.Redis;

public class RedisPolicySettings
{
    public bool AllowAdmin { get; set; }
    public int DefaultDatabase { get; set; } = 0;
    public string? InstanceName { get; set; }
}
