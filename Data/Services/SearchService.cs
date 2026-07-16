using KeyNest.Data;
using KeyNest.Models;
using Microsoft.EntityFrameworkCore;

namespace KeyNest.Data.Services
{
    public class SearchService
    {
        private readonly GenreDbContext _context;

        public SearchService(GenreDbContext context, ItemService itemService)
        {
            _context = context;
        }

        public async Task<List<Item>> SearchItemsAsync(string? searchQuerry,
                                  List<string> selectedGenres,
                                  decimal? maxPrice,
                                  string priceOrder)
        {
            var items = _context.Items
                .Include(i => i.Genres)
                .AsQueryable();


            if (!string.IsNullOrEmpty(searchQuerry))
            {
                items = items.Where(i =>
                        i.Name.ToLower().Contains(searchQuerry.ToLower()) ||
                        i.Description.ToLower().Contains(searchQuerry.ToLower()));

            }
            if (selectedGenres != null && selectedGenres.Any())
            {
                items = items.Where(i => i.Genres.Any(g => selectedGenres.Contains(g.Name)));
            }

            if (maxPrice.HasValue)
                items = items.Where(i => i.Price <= maxPrice.Value);


            if (priceOrder == "Ascending")
            {
                items = items.OrderBy(i => i.Price);
            }
            else if (priceOrder == "Descending")
            {
                items = items.OrderByDescending(i => i.Price);
            }

            return await items.ToListAsync();
        }

    }
}
