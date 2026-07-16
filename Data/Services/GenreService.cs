using KeyNest.Models;
using Microsoft.EntityFrameworkCore;

namespace KeyNest.Data.Services
{
    public class GenreService
    {
        private readonly GenreDbContext _context;

        public GenreService(GenreDbContext context)
        {
            _context = context;
        }

        public async Task<List<Genre>> GetGenresAsync()
        {
            return await _context.Genres
                .ToListAsync();
        }

        public async Task<List<Genre>> GetGenresWithItemsAsync()
        {
            return await _context.Genres
                .Include(ig => ig.Items)
                .ToListAsync();
        }

        public async Task AddGenre(Genre genre)
        {
            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();

        }

        public async Task<Genre> GetGenreByIdAsync(int genreId)
        {
            return await _context.Genres
                .FirstOrDefaultAsync(g => g.Id == genreId);
        }

        public async Task DeleteGenreAsync(int genreId)
        {
            var genre = await GetGenreByIdAsync(genreId);

            if (genre != null)
            {
                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();
            }
        }
    }
}