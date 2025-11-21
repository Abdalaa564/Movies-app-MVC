namespace AokmMovies.Services;
public interface IMovieService
{
    Task<List<Genre>> GetGenresAsync();
    Task<Movie?> GetByIdAsync(int id);
    Task<List<Movie>> GetAllAsync();
    Task<List<Movie>> GetByGenreAsync(string genre);
    Task<byte[]> ConvertPosterToBytesAsync(IFormFile posterFile);
    Task<bool> CreateAsync(MovieFormViewModel model);
    Task<bool> UpdateAsync(MovieFormViewModel model);
    Task<Movie?> GetDetailsAsync(int id);
    Task<bool> DeleteAsync(int id);
}
