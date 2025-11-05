using System.Linq;

namespace VapeStore.Models
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public int Total => Items.Sum(i => i.SubTotal);
    }
}

