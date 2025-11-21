
namespace AokmMovies.Services;

public class MovieService : IMovieService
{
    private readonly ApplicationDbContext _context;

    public MovieService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Movie>> GetAllAsync()
    {
        return await _context.Movies
            .OrderByDescending(m => m.Rate)
            .ToListAsync();
    }

    public async Task<List<Genre>> GetGenresAsync()
    {
        return await _context.Genres.OrderBy(g => g.Name).ToListAsync();
    }

    public async Task<Movie?> GetByIdAsync(int id)
    {
        return await _context.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Movie>> GetByGenreAsync(string genre)
    {
        if (string.IsNullOrWhiteSpace(genre))
            return new List<Movie>();

        var normalizedGenre = genre.ToLower();

        return await _context.Movies
            .Include(m => m.Genre)
            .Where(m => m.Genre.Name.ToLower() == normalizedGenre)
            .OrderByDescending(m => m.Rate)
            .ToListAsync();
    }

    public async Task<byte[]> ConvertPosterToBytesAsync(IFormFile posterFile)
    {
        using var memoryStream = new MemoryStream();
        await posterFile.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }

    public async Task<bool> CreateAsync(MovieFormViewModel model)
    {
        if (model == null || model.PosterFile == null || model.PosterFile.Length == 0)
            return false;

        //يحول الصورة إلى byte[] ويحفظها في قاعدة البيانات مع باقي معلومات الفيلم
        var posterData = await ConvertPosterToBytesAsync(model.PosterFile);

        //ينشئ كائن جديد من Movie ويحفظه في قاعدة البيانات
        var movie = new Movie
        {
            Title = model.Title,
            GenreId = model.GenreId,
            Year = model.Year,
            Rate = model.Rate,
            Storeline = model.Storeline,
            Poster = posterData
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(MovieFormViewModel model)
    {
        var movie = await _context.Movies.FindAsync(model.Id);

        if (movie == null)
            return false;

        movie.Title = model.Title;
        movie.GenreId = model.GenreId;
        movie.Year = model.Year;
        movie.Rate = model.Rate;
        movie.Storeline = model.Storeline;

        // لو المستخدم رفع صورة جديدة
        if (model.PosterFile != null)
        {
            movie.Poster = await ConvertPosterToBytesAsync(model.PosterFile);
        }

        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<Movie?> GetDetailsAsync(int id)
    {
        return await _context.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .SingleOrDefaultAsync(m => m.Id == id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return false;

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return true;
    }

}
