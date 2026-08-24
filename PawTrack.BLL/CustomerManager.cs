using PawTrack.DAL;
using Microsoft.EntityFrameworkCore;

namespace PawTrack.BLL;

public class CustomerManager
{
    public List<Customer> GetAllCustomers()
    {
        using var db = new AppDbContext();
        return db.Customers.Include(c => c.Pets).ToList();
    }

    public void AddCustomer(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Name))
            throw new Exception("Customer name cannot be empty.");
        using var db = new AppDbContext();
        db.Customers.Add(customer);
        db.SaveChanges();
    }

    public void DeleteCustomer(int id)
    {
        using var db = new AppDbContext();
        var customer = db.Customers.Find(id);
        if (customer != null)
        {
            db.Customers.Remove(customer);
            db.SaveChanges();
        }
    }

    public List<Customer> SearchByName(string keyword)
    {
        using var db = new AppDbContext();
        return db.Customers
            .Where(c => c.Name.ToLower().Contains(keyword.ToLower()))
            .ToList();
    }

    public void AddPet(int customerId, string petName, string species)
    {
        using var db = new AppDbContext();
        db.Pets.Add(new Pet
        {
            CustomerId = customerId,
            Name = petName,
            Species = species
        });
        db.SaveChanges();
    }

    public void DeletePet(int petId)
    {
        using var db = new AppDbContext();
        var pet = db.Pets.Find(petId);
        if (pet != null)
        {
            db.Pets.Remove(pet);
            db.SaveChanges();
        }
    }
}
