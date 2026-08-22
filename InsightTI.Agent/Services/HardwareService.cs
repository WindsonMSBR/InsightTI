using System.Management;
using InsightTI.Agent;

namespace InsightTI.Agent.Services;

public class HardwareService
{
    public string GetProcessor()
    {
        using var searcher = new ManagementObjectSearcher(
            "SELECT Name FROM Win32_Processor");

        foreach (ManagementObject processor in searcher.Get())
        {
            return processor["Name"]?.ToString() ?? "Não identificado";
        }

        return "Não identificado";
    }

    public double GetTotalRamGb()
    {
        using var searcher = new ManagementObjectSearcher(
            "SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");

        foreach (ManagementObject computer in searcher.Get())
        {
            if (computer["TotalPhysicalMemory"] != null)
            {
                ulong bytes = Convert.ToUInt64(
                    computer["TotalPhysicalMemory"]);

                double gigabytes = bytes / 1024.0 / 1024.0 / 1024.0;

                return Math.Round(gigabytes, 2);
            }
        }

        return 0;
    }

    public List<DiskInfo> GetDisks()
    
    {
        List<DiskInfo> disks = new List<DiskInfo>();

        using var searcher = new ManagementObjectSearcher(
            "SELECT Model, Size, InterfaceType FROM Win32_DiskDrive");

        foreach (ManagementObject disk in searcher.Get())
        {
            string model = disk["Model"]?.ToString()
                ?? "Não identificado";

            string interfaceType = disk["InterfaceType"]?.ToString()
                ?? "Não identificado";

            double sizeGb = 0;

            if (disk["Size"] != null)
            {
                ulong bytes = Convert.ToUInt64(disk["Size"]);

                sizeGb = Math.Round(
                    bytes / 1024.0 / 1024.0 / 1024.0,
                    2);
            }

            disks.Add(new DiskInfo
            {
                Model = model,
                SizeGb = sizeGb,
                InterfaceType = interfaceType
            });
        }

        return disks;
    }

    

    public string GetManufacturer()
{
    using var searcher = new ManagementObjectSearcher(
        "SELECT Manufacturer FROM Win32_ComputerSystem");

    foreach (ManagementObject computer in searcher.Get())
    {
        return computer["Manufacturer"]?.ToString()
            ?? "Não identificado";
    }

    return "Não identificado";
}

public string GetModel()
{
    using var searcher = new ManagementObjectSearcher(
        "SELECT Model FROM Win32_ComputerSystem");

    foreach (ManagementObject computer in searcher.Get())
    {
        return computer["Model"]?.ToString()
            ?? "Não identificado";
    }

    return "Não identificado";
}

public string GetSerialNumber()
{
    using var searcher = new ManagementObjectSearcher(
        "SELECT SerialNumber FROM Win32_BIOS");

    foreach (ManagementObject bios in searcher.Get())
    {
        return bios["SerialNumber"]?.ToString()
            ?? "Não identificado";
    }

    return "Não identificado";
}

}