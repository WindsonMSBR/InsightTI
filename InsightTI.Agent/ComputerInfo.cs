namespace InsightTI.Agent;


public class ComputerInfo
{
    public string ComputerName { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string OperatingSystem { get; set; } = string.Empty;

    public string OSVersion { get; set; } = string.Empty;

    public string Architecture { get; set; } = string.Empty;

    public string Processor { get; set; } = string.Empty;

    public double RamGb { get; set; }

    public string Manufacturer { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string SerialNumber { get; set; } = string.Empty;

    public List<DiskInfo> Disks { get; set; } = new();

    public DateTime CollectedAt { get; set; }
}