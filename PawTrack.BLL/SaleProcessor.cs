using PawTrack.DAL;
using Microsoft.EntityFrameworkCore;

namespace PawTrack.BLL;

public class SaleProcessor
{
    public void ProcessSale(int productId, int quantity)
    {
        using var db = new AppDbContext();
        var product = db.Products.Find(productId);
        if (product == null) throw new Exception("Product not found.");
        if (product.StockCount < quantity) throw new Exception("Insufficient stock.");

        product.StockCount -= quantity;

        var sale = new Sale
        {
            Date = DateTime.Now,
            ProductId = productId,
            Quantity = quantity,
            TotalAmount = product.Price * quantity
        };

        db.Sales.Add(sale);
        db.SaveChanges();
    }

    public List<Sale> GetAllSales()
    {
        using var db = new AppDbContext();
        return db.Sales.Include(s => s.Product).OrderByDescending(s => s.Date).ToList();
    }

    public decimal GetTotalRevenue()
    {
        using var db = new AppDbContext();
        return db.Sales.Any() ? db.Sales.Sum(s => s.TotalAmount) : 0;
    }

    public List<Sale> GetTodaysSales()
    {
        using var db = new AppDbContext();
        var today = DateTime.Today;
        return db.Sales
            .Include(s => s.Product)
            .Where(s => s.Date.Date == today)
            .ToList();
    }
}