namespace Core.CrossCuttingConcerns.Serilog.ConfigurationModels;

public class FileLogConfiguration
{
    public string FolderPath { get; set; } = string.Empty;

    public FileLogConfiguration(string folderPath)
    {
        FolderPath = folderPath;
    }
}
