using InsightTI.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsightTI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    [HttpPost]
    public IActionResult ReceiveInventory([FromBody] ComputerInfo computer)
    {
        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("INVENTÁRIO RECEBIDO PELA API");
        Console.WriteLine("================================");

        Console.WriteLine($"Computador: {computer.ComputerName}");
        Console.WriteLine($"Usuário: {computer.UserName}");
        Console.WriteLine($"Fabricante: {computer.Manufacturer}");
        Console.WriteLine($"Modelo: {computer.Model}");
        Console.WriteLine($"Processador: {computer.Processor}");
        Console.WriteLine($"RAM: {computer.RamGb} GB");
        Console.WriteLine($"Serial: {computer.SerialNumber}");
        Console.WriteLine($"Data da coleta: {computer.CollectedAt}");

        Console.WriteLine("================================");
        Console.WriteLine();

        return Ok(new
        {
            message = "Inventário recebido com sucesso",
            computer = computer.ComputerName
        });
    }
}