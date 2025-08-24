using Microsoft.AspNetCore.Mvc;
using WebApplicationLab.Application.Services;
using WebApplicationLab.Domain.Entities;

namespace WebApplicationLab.Controllers;

[Route("orders")]
public class OrdersController : Controller
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return View(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        return View(order);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(Order order)
    {
        if (!ModelState.IsValid)
        {
            return View(order);
        }

        await _orderService.CreateOrderAsync(order);
        return RedirectToAction("Index");
    }
}
