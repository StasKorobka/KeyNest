namespace KeyNest.Models
{
    public class Genre
    {
        public int Id { get; set; }

        public string Name { get; set; } = "Genre";

        //public List<ItemGenre> ItemGenres { get; set; } = [];
        public List<Item> Items { get; set; } = new List<Item>();
    }
}
