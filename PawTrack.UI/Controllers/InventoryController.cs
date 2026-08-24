using Microsoft.AspNetCore.Mvc;
using PawTrack.BLL;
using PawTrack.DAL;

namespace PawTrack.UI.Controllers;

public class InventoryController : Controller
{
    private readonly StockManager _stockManager = new();

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("user") == null)
            return RedirectToAction("Login", "Account");

        var products = _stockManager.GetAllProducts();
        return View(products);
    }

    [HttpPost]
    public IActionResult Add(string productName, decimal price, int stockCount)
    {
        _stockManager.AddProduct(new Product
        {
            ProductName = productName,
            Price = price,
            StockCount = stockCount
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _stockManager.DeleteProduct(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult UpdateStock(int id, int quantity)
    {
        _stockManager.UpdateStock(id, quantity);
        return RedirectToAction("Index");
    }
}