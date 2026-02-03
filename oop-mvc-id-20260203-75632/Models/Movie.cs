namespace oop_mvc_id_20260203_75632.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public int ReleaseYear { get; set; }
    }
}
