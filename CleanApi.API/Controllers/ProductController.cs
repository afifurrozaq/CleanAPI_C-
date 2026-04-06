using Microsoft.AspNetCore.Mvc;
using CleanApi.Application.Services;

namespace CleanApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _service;

    public ProductController(ProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetAll());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] string name)
    {
        var product = await _service.Create(name);
        return Ok(product);
    }
}