namespace VapeStore.Models
{
    public class CartItem
    {
        public string ProdukId { get; set; } = null!;
        public string NamaProduk { get; set; } = null!;
        public string? GambarUrl { get; set; }
        public int Harga { get; set; }
        public int Quantity { get; set; }
        public int SubTotal => Harga * Quantity;
    }
}

