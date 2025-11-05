using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using VapeStore.Models;
using VapeStore.Services;
using MongoDB.Driver;

namespace VapeStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        private readonly MongoService _mongoService;

        public CustomerController(MongoService mongoService)
        {
            _mongoService = mongoService;
        }

        // GET: Customer
        public IActionResult Index()
        {
            var customers = _mongoService.Customers.Find(_ => true).ToList();
            return View(customers);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customer/Create
        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _mongoService.Customers.InsertOne(customer);
                TempData["Success"] = "Customer berhasil ditambahkan!";
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customer/Edit/5
        public IActionResult Edit(string id)
        {
            var customer = _mongoService.Customers.Find(c => c.Id == id).FirstOrDefault();
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customer/Edit/5
        [HttpPost]
        public IActionResult Edit(string id, Customer customer)
        {
            if (ModelState.IsValid)
            {
                _mongoService.Customers.ReplaceOne(c => c.Id == id, customer);
                TempData["Success"] = "Customer berhasil diupdate!";
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customer/Delete/5
        public IActionResult Delete(string id)
        {
            var customer = _mongoService.Customers.Find(c => c.Id == id).FirstOrDefault();
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            _mongoService.Customers.DeleteOne(c => c.Id == id);
            TempData["Success"] = "Customer berhasil dihapus!";
            return RedirectToAction(nameof(Index));
        }
    }
}
