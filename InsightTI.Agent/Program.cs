using System.Text.Json;
using InsightTI.Agent;
using InsightTI.Agent.Services;

InventoryService inventoryService = new InventoryService();

ComputerInfo computer = inventoryService.Collect();

ApiService apiService = new ApiService();

await apiService.SendInventoryAsync(computer);

JsonFileService jsonFileService = new JsonFileService();

jsonFileService.Save(computer);

JsonSerializerOptions options = new JsonSerializerOptions
{
    WriteIndented = true
};

string json = JsonSerializer.Serialize(computer, options);

Console.WriteLine("====================================");
Console.WriteLine("        INSIGHTTI - AGENTE TI");
Console.WriteLine("====================================");
Console.WriteLine();

Console.WriteLine($"Computador: {computer.ComputerName}");
Console.WriteLine($"Usuário: {computer.UserName}");
Console.WriteLine($"Sistema operacional: {computer.OperatingSystem}");
Console.WriteLine($"Versão do sistema: {computer.OSVersion}");
Console.WriteLine($"Arquitetura: {computer.Architecture}");
Console.WriteLine($"Data da coleta: {computer.CollectedAt}");

Console.WriteLine();
Console.WriteLine("HARDWARE");
Console.WriteLine("------------------------------------");

Console.WriteLine($"Fabricante: {computer.Manufacturer}");
Console.WriteLine($"Modelo: {computer.Model}");
Console.WriteLine($"Número de série: {computer.SerialNumber}");
Console.WriteLine($"Processador: {computer.Processor}");
Console.WriteLine($"Memória RAM: {computer.RamGb} GB");

Console.WriteLine();
Console.WriteLine("DISCOS");
Console.WriteLine("------------------------------------");

foreach (DiskInfo disk in computer.Disks)
{
    Console.WriteLine(
        $"- {disk.Model} | {disk.SizeGb} GB | {disk.InterfaceType}");
}

Console.WriteLine();
Console.WriteLine($"Quantidade de discos: {computer.Disks.Count}");

Console.WriteLine();
Console.WriteLine("JSON GERADO");
Console.WriteLine("------------------------------------");
Console.WriteLine(json);

Console.WriteLine();
Console.WriteLine("====================================");
Console.WriteLine("Coleta concluída.");
Console.WriteLine("====================================");