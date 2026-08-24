using Microsoft.AspNetCore.Mvc;
using PawTrack.BLL;

namespace PawTrack.UI.Controllers;

public class HomeController : Controller
{
    private readonly StockManager _stockManager = new();
    private readonly CustomerManager _customerManager = new();
    private readonly SaleProcessor _saleProcessor = new();

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("user") == null)
            return RedirectToAction("Login", "Account");

        ViewBag.ProductCount = _stockManager.GetAllProducts().Count;
        ViewBag.CustomerCount = _customerManager.GetAllCustomers().Count;
        ViewBag.Revenue = _saleProcessor.GetTotalRevenue();
        ViewBag.LowStock = _stockManager.GetLowStockProducts();
        return View();
    }
}