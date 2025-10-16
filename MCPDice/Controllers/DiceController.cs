using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;

namespace MCPDice.Controllers;

[ApiController]
[Route("[controller]")]
[McpServerToolType]
public class DiceRollController(ILogger<DiceRollController> logger) : ControllerBase
{
    [HttpGet]
    [McpServerTool, Description("Roll dice: sides = number of sides, count = how many dice")]
    public IEnumerable<int> Get([FromQuery] int sides, [FromQuery] int count)
    {
        if (sides < 1 || count < 1)
            throw new ArgumentException("sides and count must be >= 1");

        var random = new Random();
        var result = new int[count];

        for (var i = 0; i < count; i++)
            result[i] = random.Next(1, sides + 1);

        logger.LogInformation("Rolling {Count} dice with {Sides} sides: {Result}", count, sides, result);

        return result;
    }
}