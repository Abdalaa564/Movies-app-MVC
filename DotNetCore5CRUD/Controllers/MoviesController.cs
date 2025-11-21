namespace AokmMovies.Controllers
{
    [Authorize]
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IToastNotification _toastNotification;
        private readonly IMovieService _movieService;

        public MoviesController(ApplicationDbContext context, IToastNotification toastNotification, IMovieService movieService)
        {
            _context = context;
            _toastNotification = toastNotification;
            _movieService = movieService;
        }

        public async Task<IActionResult> Index()
        {
            string name = User.Identity.Name;

            string id =
                User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var movies = await _movieService.GetAllAsync();
            return View(movies);
        }

        //لما المستخدم يفتح صفحة إنشاء فيلم جديد (GET) (يعني تعرض النموذج)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var viewModel = new MovieFormViewModel
            {
                Genres = await _movieService.GetGenresAsync()
            };

            return View("MovieForm", viewModel);
        }

        //لما المستخدم يرسل البيانات من النموذج (POST) (يعني تعالج البيانات المُرسلة من النموذج)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieFormViewModel model)
        {
            //لو فيه حقول ناقصة أو فيها أخطاء، يرجع النموذج نفسه مع نفس الأنواع
            if (!ModelState.IsValid)
            {
                model.Genres = await _movieService.GetGenresAsync();
                return View("MovieForm", model);
            }

            var isCreated = await _movieService.CreateAsync(model);
            if (!isCreated)
                return BadRequest();

            _toastNotification.AddSuccessToastMessage("Movie created successfully");
            //nameof علشان لو غيرت اسم الاكشن من فوق يقولي مفبش اكشن يالاسم دة
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var movie = await _movieService.GetByIdAsync(id.Value);

            if (movie == null)
                return NotFound();

            var viewModel = new MovieFormViewModel
            {
                Id = movie.Id,
                Title = movie.Title,
                GenreId = movie.GenreId,
                Rate = movie.Rate,
                Year = movie.Year,
                Storeline = movie.Storeline,
                Poster = movie.Poster,
                Genres = await _movieService.GetGenresAsync()
            };

            return View("MovieForm", viewModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MovieFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Genres = await _movieService.GetGenresAsync();
                return View("MovieForm", model);
            }
            var isUpdated = await _movieService.UpdateAsync(model);

            if (!isUpdated)
                return NotFound();

            var files = Request.Form.Files;

            _toastNotification.AddSuccessToastMessage("Movie updated successfully");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var movie = await _movieService.GetDetailsAsync(id.Value);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var isDeleted = await _movieService.DeleteAsync(id.Value);

            if (!isDeleted)
                return NotFound();

            return Ok();
        }

        public async Task<IActionResult> ByGenre(string genre)
        {
            if (string.IsNullOrEmpty(genre))
                return RedirectToAction(nameof(Index));

            var movies = await _movieService.GetByGenreAsync(genre);

            if (!movies.Any())
                ViewBag.Message = $"No movies found in the '{genre}' category.";

            Console.WriteLine($"Genre received: {genre}");

            return View("Index", movies);
        }
    }
}