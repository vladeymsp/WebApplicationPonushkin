using Microsoft.AspNetCore.Mvc;
using WebApplicationLab.Application.Services;
using WebApplicationLab.Domain.Entities;
using WebApplicationLab.Models;

namespace WebApplicationLab.Controllers;

[Route("products")]
public class ProductsController : Controller
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        return View(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return View(product);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        await _productService.AddProductAsync(product);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _productService.AddProductAsync(new Domain.Entities.Product
        {
            Name = model.Name,
            Price = model.Price,
            Description = model.Description,
            CategoryId = model.CategoryId
        });

        return RedirectToAction("Index");
    }
}
