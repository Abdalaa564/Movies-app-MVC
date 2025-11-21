
namespace AokmMovies.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        public double Rate { get; set; }

        [Required, MaxLength(2500)]
        public string Storeline { get; set; } = string.Empty;

        [Required]
        public byte[] Poster { get; set; } = Array.Empty<byte>();

        public byte GenreId { get; set; }

        public Genre Genre { get; set; } = new Genre(); 
    }
}