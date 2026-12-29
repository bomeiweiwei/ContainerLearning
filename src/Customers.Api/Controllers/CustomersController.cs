using Microsoft.AspNetCore.Mvc;

namespace Customers.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private static readonly Customer[] Data =
    [
        new(1, "Mark", "mark@example.com"), new(2, "David", "david@example.com")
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

public record Customer(int Id, string Name, string Email);
