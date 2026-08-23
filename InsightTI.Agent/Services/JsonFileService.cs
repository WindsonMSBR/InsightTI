using System.Text.Json;

namespace InsightTI.Agent.Services;

public class JsonFileService
{
    public void Save(ComputerInfo computer)
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(computer, options);

        string fileName = $"inventory-{computer.ComputerName}.json";

        File.WriteAllText(fileName, json);
    }
}