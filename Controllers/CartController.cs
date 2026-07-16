using KeyNest.Areas.Identity.Data;
using KeyNest.Data;
using KeyNest.Data.Services;
using KeyNest.Data.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KeyNest.Controllers
{
    public class CartController : Controller
    {
        private readonly GenreDbContext _context;
        private readonly CartService _cartService;
        private readonly UserManager<User> _userManager;
        private readonly ILoggingService _logger;
        public CartController(GenreDbContext context,
            CartService cartService,
            UserManager<User> userManager,
            ILoggingService logger)
        {
            _context = context;
            _cartService = cartService;
            _userManager = userManager;
            _logger = logger;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Delete(int cartItemId)
        {
            var userId = _userManager.GetUserId(User);

            var cartItem = await _cartService.GetCartItemByIdAsync(cartItemId);

            await _cartService.DeleteCartItemAsync(userId, cartItem);

            _logger.LogInformation($"Cleared cart item with ID {cartItemId} for user {userId}.\nOrderComplete");
            return RedirectToAction("Index");
        }
    }
}
