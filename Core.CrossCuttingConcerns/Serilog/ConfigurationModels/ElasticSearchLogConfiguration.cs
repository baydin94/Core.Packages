namespace Core.CrossCuttingConcerns.Serilog.ConfigurationModels;

public class ElasticsearchLogConfiguration
{
    public string Url { get; set; }
    public string IndexFormat { get; set; }
    public bool AutoRegisterTemplate { get; set; }  // Log'ların otomatik olarak günlük indexlenmesi
    public bool OverwriteTemplate { get; set; }     // Connection pool - template registration settings
    public int NumberOfShards { get; set; }         // Bir index’in fiziksel olarak parçalanmış alt kopyalarıdır. Yüksek hacimli log (örneğin milyonlarca kayıt/gün) varsa NumberOfShards 3–5 civarına çıkarılır.
    public int NumberOfReplicas { get; set; }       // Her shard’ın kaç kopyasının (replica) tutulacağını belirler.
    public string ApplicationName { get; set; }
    public string Environment { get; set; }
    public string MinimumLevel { get; set; }
    public string EncodedKey { get; set; }
    public ElasticsearchLogConfiguration()
    {
        Url = string.Empty;
        IndexFormat = string.Empty;
        NumberOfShards = 1;
        NumberOfReplicas = 1;
        ApplicationName = string.Empty;
        Environment = string.Empty;
        MinimumLevel = "Information";
        EncodedKey = string.Empty;
    }
    public ElasticsearchLogConfiguration(string url, string indexFormat, string user, bool autoRegisterTemplate, bool overwriteTemplate, int numberOfShards, int numberOfReplicas, string applicationName, string environment, string minimumLevel, string encodedKey)
    {
        Url = url;
        IndexFormat = indexFormat;
        AutoRegisterTemplate = autoRegisterTemplate;
        OverwriteTemplate = overwriteTemplate;
        NumberOfShards = numberOfShards;
        NumberOfReplicas = numberOfReplicas;
        ApplicationName = applicationName;
        Environment = environment;
        MinimumLevel = minimumLevel;
        EncodedKey = encodedKey;
    }

}
