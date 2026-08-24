using PawTrack.DAL;

namespace PawTrack.BLL;

public class StockManager
{
    public List<Product> GetAllProducts()
    {
        using var db = new AppDbContext();
        return db.Products.ToList();
    }

    public void AddProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.ProductName))
            throw new Exception("Product name cannot be empty.");
        if (product.Price <= 0)
            throw new Exception("Price must be greater than zero.");
        using var db = new AppDbContext();
        db.Products.Add(product);
        db.SaveChanges();
    }

    public void UpdateStock(int productId, int quantity)
    {
        using var db = new AppDbContext();
        var product = db.Products.Find(productId);
        if (product == null) throw new Exception("Product not found.");
        product.StockCount += quantity;
        db.SaveChanges();
    }

    public void DeleteProduct(int productId)
    {
        using var db = new AppDbContext();
        var product = db.Products.Find(productId);
        if (product != null)
        {
            db.Products.Remove(product);
            db.SaveChanges();
        }
    }

    // LINQ: Get low stock products (stock < 5)
    public List<Product> GetLowStockProducts()
    {
        using var db = new AppDbContext();
        return db.Products
            .Where(p => p.StockCount < 5)
            .OrderBy(p => p.StockCount)
            .ToList();
    }
}