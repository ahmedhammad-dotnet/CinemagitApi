using CinemagitApi.DTOS;
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;

namespace CinemagitApi.Areas.Customer
{
    [Area("customer")]

    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository cartRepositery;
        private readonly UserManager<ApplicationUser> userManager;
        public CartController(ICartRepository cartRepositery, UserManager<ApplicationUser> userManager)
        {
            this.cartRepositery = cartRepositery;
            this.userManager = userManager;
        }
        [HttpPost("AddToCart")]
        public IActionResult AddToCart(int count, int movieId)
        {
            var user = userManager.GetUserId(User);
            if (user == null)
            {
                return BadRequest("Please, log in before proceeding with the purchase.");

            }
            Cart cart = new Cart()
            {
                count = count,
                MovieId = movieId,
                ApplicationUserId = user
            };
            var cartMenuItem = cartRepositery.GetOne(expression: e => e.MovieId == movieId && e.ApplicationUserId == user);

            if (cartMenuItem == null)
            {
                cartRepositery.Add(cart);
            }
            else
            {
                cartMenuItem.count += count;
            }
            cartRepositery.Save();

            return Ok();
        }
        [HttpGet("Index")]
        public IActionResult Index()
        {

            var ApplicationUserId = userManager.GetUserId(User);

            var cartMenuItem = cartRepositery.GetAll([e => e.MovieId], e => e.ApplicationUserId == ApplicationUserId).ToList();
            ShoppingCart shoppingCart = new()
            {
                carts = cartMenuItem,
                totalCarts = (double)cartMenuItem.Sum(e => e.Movie.Price * e.count)
            };

            return Ok(shoppingCart);
        }
        [HttpPut("Increment")]

        public IActionResult Increment(int movieId)
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var MenuItem = cartRepositery.GetOne(expression: e => e.ApplicationUserId == ApplicationUserId && e.MovieId == movieId);

            if (MenuItem != null)
            {
                MenuItem.count++;
                cartRepositery.Save();

                return Ok();
            }

            return NotFound();
        }
        [HttpPut("Decrement")]

        public IActionResult Decrement(int movieId)
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var MenuItem = cartRepositery.GetOne(expression: e => e.ApplicationUserId == ApplicationUserId && e.MovieId == movieId);

            if (MenuItem != null)
            {
                MenuItem.count--;
                if (MenuItem.count > 0)

                    cartRepositery.Save();

                else
                    MenuItem.count = 1;

                return Ok();
            }

            return NotFound();
        }
        [HttpPut("Delete")]
        public IActionResult Delete(int movieId)
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var MenuItem = cartRepositery.GetOne(expression: e => e.ApplicationUserId == ApplicationUserId && e.MovieId == movieId);

            if (MenuItem != null)
            {
                cartRepositery.Delete(MenuItem);
                cartRepositery.Save();

                return Ok();
            }

            return NotFound();
        }
        [HttpPost("Pay")]
        public IActionResult Pay()
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var cartMenuItem = cartRepositery.GetAll([e => e.MovieId], e => e.ApplicationUserId == ApplicationUserId).ToList();

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/checkout/success",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/checkout/cancel",
            };

            foreach (var item in cartMenuItem)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Movie.Name,
                        },
                        UnitAmount = (long)item.Movie.Price * 100,
                    },
                    Quantity = item.count,
                });
            }

            var service = new SessionService();
            var session = service.Create(options);
            return Created(session.Url, cartMenuItem);
        }
    }
}
