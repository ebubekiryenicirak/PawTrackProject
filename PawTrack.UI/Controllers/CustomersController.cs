using Microsoft.AspNetCore.Mvc;
using PawTrack.BLL;
using PawTrack.DAL;

namespace PawTrack.UI.Controllers;

public class CustomersController : Controller
{
    private readonly CustomerManager _customerManager = new();

    public IActionResult Index(string search = "")
    {
        if (HttpContext.Session.GetString("user") == null)
            return RedirectToAction("Login", "Account");

        var customers = string.IsNullOrEmpty(search)
            ? _customerManager.GetAllCustomers()
            : _customerManager.SearchByName(search);

        ViewBag.Search = search;
        return View(customers);
    }

    [HttpPost]
    public IActionResult Add(string name, string phone, string email)
    {
        _customerManager.AddCustomer(new Customer
        {
            Name = name,
            Phone = phone,
            Email = email
        });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AddPet(int customerId, string petName, string species)
    {
        _customerManager.AddPet(customerId, petName, species);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult DeletePet(int petId)
    {
        _customerManager.DeletePet(petId);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _customerManager.DeleteCustomer(id);
        return RedirectToAction("Index");
    }
}
