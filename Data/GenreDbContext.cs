using KeyNest.Areas.Identity.Data;
using KeyNest.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KeyNest.Data
{
    public class GenreDbContext : IdentityDbContext<User>
    {
        public DbSet<Item> Items { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Genre> Genres { get; set; }
        //public DbSet<ItemGenre> ItemGenres { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }


        public GenreDbContext(DbContextOptions<GenreDbContext> options)
            : base(options) 
        {
            
        }

        // seed data for initial items
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            SeedData(modelBuilder);
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<ItemGenre>()
            //.HasKey(ig => new { ig.ItemId, ig.GenreId });

            //modelBuilder.Entity<ItemGenre>()
            //    .HasOne(ig => ig.Item)
            //    .WithMany(i => i.ItemGenres)
            //    .HasForeignKey(ig => ig.ItemId);

            //modelBuilder.Entity<ItemGenre>()
            //    .HasOne(ig => ig.Genre)
            //    .WithMany(g => g.ItemGenres)
            //    .HasForeignKey(ig => ig.GenreId);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {

            //modelBuilder.Entity<Genre>().HasData(
            //    new Genre
            //    {
            //        Id = 1,
            //        Name = "Laptop"
            //    },

            //    );
            // Seed Genres
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action" },
                new Genre { Id = 2, Name = "Adventure" },
                new Genre { Id = 3, Name = "Shooter" },
                new Genre { Id = 4, Name = "Horror" },
                new Genre { Id = 5, Name = "Survival" }
            );
            modelBuilder.Entity<Item>().HasData(
                new Item
                {
                    Id = 1,
                    Name = "Red Dead Redemtion 2",
                    Description = "",
                    //Genres = new List<Genre> { new Genre { Id = 1, Name = "Action" } },
                    Developer = "Rockstar Games",
                    Publisher = "Rockstar Games",
                    ReleaseDate = new DateOnly(2018, 10, 26),
                    Languages = new List<string> { "English", "Spanish", "French" },
                    Key = "RDR2-KEY-12345",
                    Price = 20.00m,
                    Discount = 5,
                    ImageUrl = "https://www.vgchartz.com/articles_media/images/red-dead-redemption-2-cover-art-1.jpg"
                },
                new Item
                {
                    Id = 2,
                    Name = "Grand Theft Auto V",
                    Description = "Open-world action-adventure game.",
                    //Genres = new List<Genre> { 
                    //    new Genre { Id = 1, Name = "Action" },
                    //    new Genre { Id = 2, Name = "Adventure" }
                    //},
                    Developer = "Rockstar North",
                    Publisher = "Rockstar Games",
                    ReleaseDate = new DateOnly(2013, 9, 17),
                    Languages = new List<string> { "English", "Spanish", "French" },
                    Key = "GTA5-KEY-67890",
                    Price = 8.00m,
                    ImageUrl = "https://media.rockstargames.com/rockstargames/img/global/news/upload/actual_1364906194.jpg"
                },
                new Item
                {
                    Id = 3,
                    Name = "Call of Duty: Modern Warfare",
                    Description = "First-person shooter game.",
                    //Genres = new List<Genre> { new Genre { Id = 3, Name = "Shooter" },
                    //new Genre { Id = 1, Name = "Action" } },
                    Developer = "Infinity Ward",
                    Publisher = "Activision",
                    ReleaseDate = new DateOnly(2019, 10, 25),
                    Languages = new List<string> { "English", "Spanish", "French", "German", "Italian", "Portuguese", "Russian" },
                    Key = "CODMW-KEY-54321",
                    Price = 30.00m,
                    ImageUrl = "https://upload.wikimedia.org/wikipedia/en/1/1f/Call_of_Duty_Modern_Warfare_%282019%29_cover.jpg"
                },
                new Item
                {
                    Id = 4,
                    Name = "Resident Evil Requiem",
                    Description = "Horror game.",
                    //Genres = new List<Genre> { new Genre { Id = 4, Name = "Horror" },
                    //new Genre { Id = 5, Name = "Survival" } },
                    Developer = "Capcom",
                    Publisher = "Capcom",
                    ReleaseDate = new DateOnly(2026, 2, 27),
                    Languages = new List<string> { "English", "Spanish", "French", "German", "Italian", "Portuguese", "Russian", "Japanese", "Korean", },
                    Key = "RER-KEY-98765",
                    Price = 60.00m,
                    ImageUrl = "https://upload.wikimedia.org/wikipedia/en/1/15/Resident_Evil_Requiem_Cover_Art.jpg"
                }
            );

            // Seed Many-to-Many зв'язків
            modelBuilder.Entity<Item>()
                .HasMany(i => i.Genres)
                .WithMany(g => g.Items)
                .UsingEntity<Dictionary<string, object>>(
                    "ItemGenre",  // назва проміжної таблиці
                    j => j
                        .HasOne<Genre>()
                        .WithMany()
                        .HasForeignKey("GenresId")
                        .HasPrincipalKey(nameof(Genre.Id)),
                    j => j
                        .HasOne<Item>()
                        .WithMany()
                        .HasForeignKey("ItemsId")
                        .HasPrincipalKey(nameof(Item.Id)),
                    j =>
                    {
                        j.HasKey("ItemsId", "GenresId");
                        j.HasData(
                            new { ItemsId = 1, GenresId = 1 },  // Red Dead Redemption 2 → Action
                            new { ItemsId = 1, GenresId = 2 },   // Red Dead Redemption 2 → Adventure
                            new { ItemsId = 2, GenresId = 1 },  // Grand Theft Auto V → Action
                            new { ItemsId = 2, GenresId = 2 },   // Grand Theft Auto V → Adventure
                            new { ItemsId = 3, GenresId = 1 },  // Call of Duty: Modern Warfare → Action
                            new { ItemsId = 3, GenresId = 3 },   // Call of Duty: Modern Warfare → Shooter
                            new { ItemsId = 4, GenresId = 4 },  // Resident Evil Requiem → Horror
                            new { ItemsId = 4, GenresId = 5 }   // Resident Evil Requiem → Survival
                        );
                    });

        }
    }
}