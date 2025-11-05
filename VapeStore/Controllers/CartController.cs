using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VapeStore.Models;
using VapeStore.Services;
using MongoDB.Driver;

namespace VapeStore.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly MongoService _mongoService;
        private const string CartSessionKey = "CartItems";

        public CartController(MongoService mongoService)
        {
            _mongoService = mongoService;
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(string produkId, int quantity = 1)
        {
            var produk = _mongoService.Produks.Find(p => p.Id == produkId).FirstOrDefault();
            if (produk == null) return NotFound();

            if (produk.Stok < quantity)
            {
                TempData["Error"] = "Stok tidak mencukupi!";
                return RedirectToAction("Index", "Produk");
            }

            var cart = GetCart();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProdukId == produkId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProdukId = produk.Id!,
                    NamaProduk = produk.NamaProduk,
                    GambarUrl = produk.GambarUrl,
                    Harga = produk.Harga,
                    Quantity = quantity
                });
            }

            SaveCart(cart);
            TempData["Success"] = "Produk ditambahkan ke keranjang!";
            return RedirectToAction("Index", "Produk");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(string produkId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProdukId == produkId);
            if (item != null)
            {
                cart.Items.Remove(item);
                SaveCart(cart);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(string produkId, int quantity)
        {
            if (quantity <= 0)
            {
                return RemoveFromCart(produkId);
            }

            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProdukId == produkId);
            if (item != null)
            {
                var produk = _mongoService.Produks.Find(p => p.Id == produkId).FirstOrDefault();
                if (produk != null && produk.Stok >= quantity)
                {
                    item.Quantity = quantity;
                    SaveCart(cart);
                }
                else
                {
                    TempData["Error"] = "Stok tidak mencukupi!";
                }
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Keranjang kosong!";
                return RedirectToAction("Index");
            }
            return View(cart);
        }

        [HttpPost]
        public IActionResult ProcessCheckout(string customerId, string alamat)
        {
            var cart = GetCart();
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Keranjang kosong!";
                return RedirectToAction("Index");
            }

            // TODO: Save order to database
            // For now, just clear cart
            ClearCart();
            TempData["Success"] = "Pesanan berhasil diproses!";
            return RedirectToAction("Index", "Home");
        }

        private CartViewModel GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new CartViewModel();
            }
            return JsonSerializer.Deserialize<CartViewModel>(cartJson) ?? new CartViewModel();
        }

        private void SaveCart(CartViewModel cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
        }
    }
}

