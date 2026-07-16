using KeyNest.Areas.Identity.Data;
using KeyNest.Data;
using KeyNest.Data.Services;
using KeyNest.Data.Services.Interfaces;
using KeyNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace KeyNest.Controllers
{
    public class ItemController : Controller
    {
        private readonly GenreDbContext _context;
        private readonly ItemService _itemService;
        private readonly CartService _cartService;
        private readonly GenreService _categoryService;
        private readonly SearchService _searchService;
        private readonly ReviewService _reviewService;
        private readonly WishlistService _wishlistService;
        private readonly UserManager<User> _userManager;

        private readonly ILoggingService _logger;

        public ItemController(GenreDbContext context,
            ItemService itemService,
            CartService cartService,
            GenreService categoryService,
            SearchService searchService,
            ReviewService reviewService,
            WishlistService wishlistService,
            UserManager<User> userManager,
            ILoggingService logger)
        {
            _context = context;
            _itemService = itemService;
            _cartService = cartService;
            _categoryService = categoryService;
            _searchService = searchService;
            _reviewService = reviewService;
            _wishlistService = wishlistService;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _itemService.GetItemsAsync();
            var genres = await _categoryService.GetGenresAsync();

            ViewBag.Genres = genres;

            return View(items);
        }

        [Authorize]
        [HttpPost]
        public async Task Buy(int itemId)
        {
            var userId = _userManager.GetUserId(User);
            await _cartService.AddItemToCartAsync(userId, itemId);

            _logger.LogInformation($"Item with ID {itemId} added to cart for user {userId}.");
        }
        public async Task<IActionResult> ViewItem(int itemID)
        {
            var item = await _itemService.GetItemByIdAsync(itemID);

            if (item == null)
            {
                _logger.LogError($"Item with ID {itemID} not found.");
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            try
            {
                bool isInWishlist = await _wishlistService.IsItemInWishlistAsync(userId, itemID);
                bool userHasReviewes = await _reviewService.HasReview(userId, itemID);
                int reviewId = await _reviewService.GetReviewIdByUserId(userId, itemID);

                ViewBag.IsInWishlist = isInWishlist;
                ViewBag.ReviewId = reviewId;
                ViewBag.UserHasReviewes = userHasReviewes;
            }
            catch
            {
                ViewBag.UserHasReviewes = false;
            }
            
            return View(item);
            
            
        }

        [HttpPost]
        public async Task<IActionResult> Search(string? searchQuery,
                                       List<string> SelectedGenres,
                                       decimal? maxPrice,
                                       string priceOrder = "Ascending")
        {
            var items = await _searchService.SearchItemsAsync(searchQuery, SelectedGenres, maxPrice, priceOrder);

            var genres = await _categoryService.GetGenresAsync();

            ViewBag.Genres = genres;
            ViewBag.SelectedGenres = SelectedGenres ?? new List<string>();   // важливо для чекбоксів
            ViewBag.SearchQuery = searchQuery ?? string.Empty;
            ViewBag.MaxPrice = maxPrice ?? 1000;
            ViewBag.PriceOrder = priceOrder;

            if (items == null || !items.Any())
            {
                ViewBag.Message = "No items found.";
            }

            return View("Index", items);
            //var items = await _searchService.SearchItemsAsync(searchQuery, genre, maxPrice, priceOrder);
            //var genres = await _categoryService.GetGenresAsync();

            //ViewBag.Genres = genres;


            //ViewBag.SelectedGenre = genre ?? "All";
            //ViewBag.SearchQuery = searchQuery ?? string.Empty;
            //ViewBag.MaxPrice = maxPrice ?? 1000;
            //ViewBag.PriceOrder = priceOrder ?? "Ascending";

            //if (items == null || items.Count == 0)
            //{
            //    ViewBag.Message = "No items found.";
            //}

            //return View("Index", items);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var items = await _itemService.GetItemsAsync();
            return View(items);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Genres = new SelectList(_context.Genres.ToList(), "Id", "Name");

            ViewBag.AllGenres = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            ViewBag.SelectedGenreIds = new List<int>();

            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Item item, List<int> SelectedGenreIds, List<string> SelectedLanguages)
        {
            if (ModelState.IsValid)
            {

                if (SelectedGenreIds != null && SelectedGenreIds.Any())
                {
                    var genres = await _context.Genres
                        .Where(g => SelectedGenreIds.Contains(g.Id))
                        .ToListAsync();

                    item.Genres = genres;
                }

                // Мови
                if (SelectedLanguages != null && SelectedLanguages.Any())
                {
                    item.Languages = SelectedLanguages;
                }

                _context.Add(item);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Manage));
            }

            ViewBag.AllGenres = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            ViewBag.SelectedGenreIds = SelectedGenreIds ?? new List<int>();

            return View(item);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _itemService.GetItemByIdAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            //ViewBag.Genres = new SelectList(_context.Genres.ToList(), "Id", "Name", item.Genres);
            ViewBag.AllGenres = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            ViewBag.SelectedGenreIds = item.Genres.Select(g => g.Id).ToList();
            return View(item);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(Item item, List<int> SelectedGenreIds, List<string> SelectedLanguages)
        {
            if (ModelState.IsValid)
            {
                var existingItem = await _context.Items
                    .Include(i => i.Genres)
                    .FirstOrDefaultAsync(i => i.Id == item.Id);

                if (existingItem == null) return NotFound();

                // Оновлюємо основні поля
                existingItem.Name = item.Name;
                existingItem.Description = item.Description;
                existingItem.Price = item.Price;
                existingItem.Discount = item.Discount;
                existingItem.Developer = item.Developer;
                existingItem.Publisher = item.Publisher;
                existingItem.ReleaseDate = item.ReleaseDate;
                existingItem.Key = item.Key;
                existingItem.ImageUrl = item.ImageUrl;

                // Оновлюємо жанри
                existingItem.Genres.Clear();
                if (SelectedGenreIds != null && SelectedGenreIds.Any())
                {
                    var genres = await _context.Genres
                        .Where(g => SelectedGenreIds.Contains(g.Id))
                        .ToListAsync();
                    existingItem.Genres.AddRange(genres);
                }

                // Оновлюємо мови
                existingItem.Languages = SelectedLanguages ?? new List<string>();

                await _context.SaveChangesAsync();

                return RedirectToAction("Manage");
            }

            // Якщо помилка валідації
            ViewBag.AllGenres = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            ViewBag.SelectedGenreIds = SelectedGenreIds ?? new List<int>();

            return View(item);

            //await _itemService.UpdateItemAsync(item);

            //return RedirectToAction("Manage");
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _itemService.DeleteItemAsync(id);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Attempted to delete itemViewModel with ID {id}, but it was not found: {ex.Message}");
                return NotFound(ex.Message);
            }


            return NoContent(); // 204
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportDataToExcel()
        {
            var items = await _itemService.GetItemsAsync();

            ExcelPackage.License.SetNonCommercialPersonal("Stas"); //This will also set the Author property to the name provided in the argument.
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Items");
                
                // Заголовки
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Name";
                worksheet.Cells[1, 3].Value = "Description";
                worksheet.Cells[1, 4].Value = "Genres";
                worksheet.Cells[1, 5].Value = "Price ($)";
                worksheet.Cells[1, 6].Value = "Discount (%)";
                worksheet.Cells[1, 7].Value = "Developer";
                worksheet.Cells[1, 8].Value = "Publisher";
                worksheet.Cells[1, 9].Value = "Release Date";
                
                // Дані
                for (int i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    string genres = string.Join(", ", item.Genres.Select(g => g.Name));
                    worksheet.Column(i+2).AutoFit();
                    worksheet.Cells[i + 2, 1].Value = item.Id;
                    worksheet.Cells[i + 2, 2].Value = item.Name;
                    worksheet.Cells[i + 2, 3].Value = item.Description;
                    worksheet.Cells[i + 2, 4].Value = genres;
                    worksheet.Cells[i + 2, 5].Value = item.Price;
                    worksheet.Cells[i + 2, 6].Value = item.Discount;
                    worksheet.Cells[i + 2, 7].Value = item.Developer;
                    worksheet.Cells[i + 2, 8].Value = item.Publisher;
                    worksheet.Cells[i + 2, 9].Value = item.ReleaseDate.ToShortDateString();
                }

                
                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Items.xlsx");
            }

            //return items;
        }

    }
}