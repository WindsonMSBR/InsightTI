using System.Runtime.InteropServices;

namespace InsightTI.Agent.Services;

public class InventoryService
{
    private readonly HardwareService _hardwareService;

    public InventoryService()
    {
        _hardwareService = new HardwareService();
    }

    public ComputerInfo Collect()
    {
        ComputerInfo computer = new ComputerInfo();

        computer.ComputerName = Environment.MachineName;
        computer.UserName = Environment.UserName;
        computer.OperatingSystem = RuntimeInformation.OSDescription;
        computer.OSVersion = Environment.OSVersion.Version.ToString();
        computer.Architecture = RuntimeInformation.OSArchitecture.ToString();

        computer.Processor = _hardwareService.GetProcessor();
        computer.RamGb = _hardwareService.GetTotalRamGb();
        computer.Disks = _hardwareService.GetDisks();
        computer.Manufacturer = _hardwareService.GetManufacturer();
        computer.Model = _hardwareService.GetModel();
        computer.SerialNumber = _hardwareService.GetSerialNumber();
        computer.CollectedAt = DateTime.Now;

        return computer;
    }
}