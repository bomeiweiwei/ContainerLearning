using Microsoft.AspNetCore.Mvc;

namespace Products.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly Product[] Data =
    [
        new(1, "Keyboard", 1200m), new(2, "Mouse", 600m)
    ];

    [HttpGet]
    public IActionResult GetAll()
    {
        Response.Headers["X-App-Version"] = "1.1.0";

        return Ok(Data);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        Response.Headers["X-App-Version"] = "1.1.0";

        var item = Data.FirstOrDefault(x => x.Id == id);

        return item is null ? NotFound() : Ok(item);
    }
}

public record Product(int Id, string Name, decimal Price);
