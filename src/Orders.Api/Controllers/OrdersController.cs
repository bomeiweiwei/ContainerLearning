using Microsoft.AspNetCore.Mvc;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private static readonly Order[] Data =
    [
        new(1, "ORD-001", 1200m), new(2, "ORD-002", 600m)
    ];

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(Data);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = Data.FirstOrDefault(x => x.Id == id);

        return item is null ? NotFound() : Ok(item);
    }
}

public record Order(int Id, string OrderNumber, decimal Amount);
