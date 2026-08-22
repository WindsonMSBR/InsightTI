using System.Runtime.InteropServices;
using InsightTI.Agent;
using InsightTI.Agent.Services;

HardwareService hardware = new HardwareService();

string processor = hardware.GetProcessor();

double ram = hardware.GetTotalRamGb();

List<DiskInfo> disks = hardware.GetDisks();

string manufacturer = hardware.GetManufacturer();

string model = hardware.GetModel();

string serialNumber = hardware.GetSerialNumber();

ComputerInfo computer = new ComputerInfo();

computer.ComputerName = Environment.MachineName;
computer.UserName = Environment.UserName;
computer.OperatingSystem = RuntimeInformation.OSDescription;
computer.OSVersion = Environment.OSVersion.Version.ToString();
computer.Architecture = RuntimeInformation.OSArchitecture.ToString();

Console.WriteLine("====================================");
Console.WriteLine("        INSIGHTTI - AGENTE TI");
Console.WriteLine("====================================");
Console.WriteLine();

Console.WriteLine($"Computador: {computer.ComputerName}");
Console.WriteLine($"Usuário: {computer.UserName}");
Console.WriteLine($"Sistema operacional: {computer.OperatingSystem}");
Console.WriteLine($"Versão do sistema: {computer.OSVersion}");
Console.WriteLine($"Arquitetura: {computer.Architecture}");
Console.WriteLine($"Processador: {processor}");
Console.WriteLine($"Memória RAM: {ram} GB");
Console.WriteLine($"Fabricante: {manufacturer}");
Console.WriteLine($"Modelo: {model}");
Console.WriteLine($"Número de série: {serialNumber}");

Console.WriteLine("Discos:");

foreach (DiskInfo disk in disks)
{
    Console.WriteLine(
        $"- {disk.Model} | {disk.SizeGb} GB | {disk.InterfaceType}");
}

Console.WriteLine($"Quantidade de discos encontrados: {disks.Count}");

Console.WriteLine();

Console.WriteLine("====================================");
Console.WriteLine("Coleta concluída.");
Console.WriteLine("====================================");