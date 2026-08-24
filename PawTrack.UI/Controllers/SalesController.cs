using Microsoft.AspNetCore.Mvc;
using PawTrack.BLL;

namespace PawTrack.UI.Controllers;

public class SalesController : Controller
{
    private readonly SaleProcessor _saleProcessor = new();
    private readonly StockManager _stockManager = new();

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("user") == null)
            return RedirectToAction("Login", "Account");

        ViewBag.Products = _stockManager.GetAllProducts();
        ViewBag.Sales = _saleProcessor.GetAllSales();
        return View();
    }

    [HttpPost]
    public IActionResult ProcessSale(int productId, int quantity)
    {
        try
        {
            _saleProcessor.ProcessSale(productId, quantity);
            TempData["Success"] = "Sale completed successfully!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Index");
    }
}