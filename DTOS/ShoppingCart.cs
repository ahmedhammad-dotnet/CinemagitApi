using CinemagitApi.Models;

namespace CinemagitApi.DTOS
{
    public class ShoppingCart
    {
        public double totalCarts { get; set; }
        public List<Cart> carts { get; set; }
    }
}
