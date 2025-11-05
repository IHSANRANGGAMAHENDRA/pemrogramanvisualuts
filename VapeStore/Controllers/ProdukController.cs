using Microsoft.AspNetCore.Mvc;
using VapeStore.Models;
using VapeStore.Services;
using MongoDB.Driver;
using Microsoft.AspNetCore.Authorization;

namespace VapeStore.Controllers
{
    public class ProdukController : Controller
    {
        private readonly MongoService _mongoService;

        public ProdukController(MongoService mongoService)
        {
            _mongoService = mongoService;
        }

        public IActionResult Index()
        {
            var produkList = _mongoService.Produks.Find(_ => true).ToList();
            return View(produkList);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Produk produk)
        {
            if (ModelState.IsValid)
            {
                _mongoService.Produks.InsertOne(produk);
                TempData["Success"] = "Menu berhasil ditambahkan!";
                return RedirectToAction(nameof(Index));
            }
            return View(produk);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(string id)
        {
            var produk = _mongoService.Produks.Find(p => p.Id == id).FirstOrDefault();
            return produk == null ? NotFound() : View(produk);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(string id, Produk produk)
        {
            if (!ModelState.IsValid)
                return View(produk);

            _mongoService.Produks.ReplaceOne(p => p.Id == id, produk);
            TempData["Success"] = "Menu berhasil diupdate!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(string id)
        {
            var produk = _mongoService.Produks.Find(p => p.Id == id).FirstOrDefault();
            return produk == null ? NotFound() : View(produk);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(string id)
        {
            _mongoService.Produks.DeleteOne(p => p.Id == id);
            TempData["Success"] = "Menu berhasil dihapus!";
            return RedirectToAction(nameof(Index));
        }
    }
}
