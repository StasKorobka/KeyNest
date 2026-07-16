using KeyNest.Areas.Identity.Data;
using KeyNest.Data.Services;
using KeyNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.ComponentModel;

namespace KeyNest.Controllers
{
    public class OrderController : Controller
    {
        private readonly CartService _cartService;
        private readonly UserManager<User> _userManager;
        private readonly OrderService _orderService;
        public OrderController(CartService cartService,
            OrderService orderService,
            UserManager<User> userManager)
        {
            _cartService = cartService;
            _orderService = orderService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var cartItems = GetCartItemsAsync().Result;

            return View(cartItems);
        }

        [Authorize]
        public async Task<IActionResult> Make()
        {
            var userId = _userManager.GetUserId(User);
            var cartItems = GetCartItemsAsync().Result;

            if (cartItems.Count == 0)
            {
                return RedirectToAction("Index", "Item");
            }

            await _orderService.SaveOrder(userId);

            //Clear the cart.
            //await _cartService.ClearCartAsync(userId);

            TempData["SuccessMessage"] = "Your purchase has been completed!";
            return RedirectToAction("RevealKeys", "Order");
        }

        [Authorize]
        public async Task<IActionResult> RevealKeys()
        {
            var userId = _userManager.GetUserId(User);
            var cartItems = GetCartItemsAsync().Result;



            if (cartItems.Count == 0)
            {
                return RedirectToAction("Index", "Item");
            }
            //await _cartService.ClearCartAsync(userId);
            return View(cartItems);
        }

        public async Task<IActionResult> History()
        {
            var userId = _userManager.GetUserId(User);
            var orders = await _orderService.GetOrdersByUserIdAsync(userId);

            return View(orders);
        }

        public async Task<IActionResult> RedirectToHome()
        {
            var userId = _userManager.GetUserId(User);
            await _cartService.ClearCartAsync(userId);

            return RedirectToAction("Index", "Item");
        }

        private async Task<List<CartItem>> GetCartItemsAsync()
        {
            var userId = _userManager.GetUserId(User);
            var cartItems = await _cartService.GetCartItemsAsync(userId);

            return cartItems;
        }
    }
}
