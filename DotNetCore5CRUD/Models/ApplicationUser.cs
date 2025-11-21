
namespace AokmMovies.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string Address { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
    }
}
