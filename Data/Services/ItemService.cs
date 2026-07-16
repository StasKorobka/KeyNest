using KeyNest.Data.Services.Interfaces;
using KeyNest.Models;
using Microsoft.EntityFrameworkCore;

namespace KeyNest.Data.Services
{
    public class ItemService
    {
        private readonly GenreDbContext _context;
        private readonly ILoggingService _logger;

        public ItemService(GenreDbContext context, ILoggingService logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<List<Item>> GetItemsAsync()
        {
            return await _context.Items
                .Include(i => i.Genres)
                .Include(i => i.Reviews)
                .ToListAsync();
        }

        public async Task<Item> GetItemByIdAsync(int id)
        {
            return await _context.Items
                    .Include(i => i.Reviews)
                    .Include(i => i.Genres)
                    .FirstOrDefaultAsync(I => I.Id == id);

        }

        public async Task AddItemAsync(Item item)
        {
            if (item == null)
            {
                _logger.LogError("Attempted to add a null item.");
                throw new ArgumentNullException(nameof(item), "Item cannot be null.");
            }

            _context.Items.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateItemAsync(Item item)
        {
            _context.Items.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(int id)
        {
            var item = await GetItemByIdAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Item with ID {id} deleted successfully.");
            }
            else
            {
                //_logger.LogWarning($"Attempted to delete item with ID {id}, but it was not found.");
                throw new KeyNotFoundException($"Item with ID {id} not found.");
            }
        }

        public async Task<decimal> GetAvarageRatingAsync(int id)
        {
            var item = await GetItemByIdAsync(id);

            if (item.Reviews.Count == 0) return 0;
            return (decimal)item.Reviews.Average(r => (int)r.Rating);
        }
    }
}