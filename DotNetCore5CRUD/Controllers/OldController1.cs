

//namespace AokmMovies.Controllers
//{
//    public class MoviesController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly IToastNotification _toastNotification;
//        private readonly List<string> _allowedExtenstions = FileSettings.AllowedExtenstionsList;
//        private readonly long _maxAllowedPosterSize = FileSettings.MaxFileSizeInBytes;

//        public MoviesController(ApplicationDbContext context, IToastNotification toastNotification)
//        {
//            _context = context;
//            _toastNotification = toastNotification;
//        }

//        public async Task<IActionResult> ByGenre(string genre)
//        {
//            if (string.IsNullOrEmpty(genre))
//                return RedirectToAction(nameof(Index));

//            var movies = await _context.Movies
//                .Include(m => m.Genre)
//                .Where(m => m.Genre.Name.ToLower() == genre.ToLower())
//                .OrderByDescending(m => m.Rate)
//                .ToListAsync();

//            if (!movies.Any())
//                ViewBag.Message = $"No movies found in the '{genre}' category.";

//            Console.WriteLine($"Genre received: {genre}");

//            return View("Index", movies);
//        }

//        public async Task<IActionResult> Index()
//        {
//            var movies = await _context.Movies.OrderByDescending(m => m.Rate).ToListAsync();
//            return View(movies);
//        }

//        //لما المستخدم يفتح صفحة إنشاء فيلم جديد (GET) (يعني تعرض النموذج)

//        public async Task<IActionResult> Create()
//        {
//            var viewModel = new MovieFormViewModel
//            {
//                Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync()
//            };

//            return View("MovieForm", viewModel);
//        }

//        //لما المستخدم يرسل البيانات من النموذج (POST) (يعني تعالج البيانات المُرسلة من النموذج)

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(MovieFormViewModel model)
//        {
//            //لو فيه حقول ناقصة أو فيها أخطاء، يرجع النموذج نفسه مع نفس الأنواع
//            if (!ModelState.IsValid)
//            {
//                model.Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync();
//                return View("MovieForm", model);
//            }

//            //إذا المستخدم ما رفع صورة (Poster)، يظهر له خطأ
//            var files = Request.Form.Files;

//            if (!files.Any())
//            {
//                model.Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync();
//                ModelState.AddModelError("Poster", "Please select movie poster!");
//                return View("MovieForm", model);
//            }

//            //يتأكد إن الصورة من نوع PNG أو JPG أو TIF
//            var poster = files.FirstOrDefault();

//            if (!_allowedExtenstions.Contains(Path.GetExtension(poster.FileName).ToLower()))
//            {
//                model.Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync();
//                ModelState.AddModelError("Poster", "Only .PNG, .JPG .TIF images are allowed!");
//                return View("MovieForm", model);
//            }

//            //إذا حجم الصورة أكبر من الحد المسموح (مثلاً 1MB)، يرجع خطأ
//            if (poster.Length > _maxAllowedPosterSize)
//            {
//                model.Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync();
//                ModelState.AddModelError("Poster", "Poster cannot be more than 1 MB!");
//                return View("MovieForm", model);
//            }

//            //يحول الصورة إلى byte[] ويحفظها في قاعدة البيانات مع باقي معلومات الفيلم
//            using var dataStream = new MemoryStream();

//            await poster.CopyToAsync(dataStream);

//            //ينشئ كائن جديد من Movie ويحفظه في قاعدة البيانات
//            var movies = new Movie
//            {
//                Title = model.Title,
//                GenreId = model.GenreId,
//                Year = model.Year,
//                Rate = model.Rate,
//                Storeline = model.Storeline,
//                Poster = dataStream.ToArray()
//            };

//            _context.Movies.Add(movies);
//            _context.SaveChanges();

//            _toastNotification.AddSuccessToastMessage("Movie created successfully");
//            //nameof علشان لو غيرت اسم الاكشن من فوق يقولي مفبش اكشن يالاسم دة
//            return RedirectToAction(nameof(Index));
//        }

//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//                return BadRequest();

//            var movie = await _context.Movies.FindAsync(id);

//            if (movie == null)
//                return NotFound();

//            var viewModel = new MovieFormViewModel
//            {
//                Id = movie.Id,
//                Title = movie.Title,
//                GenreId = movie.GenreId,
//                Rate = movie.Rate,
//                Year = movie.Year,
//                Storeline = movie.Storeline,
//                Poster = movie.Poster,
//                Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync()
//            };

//            return View("MovieForm", viewModel);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(MovieFormViewModel model)
//        {
//            if (!ModelState.IsValid)
//            {
//                model.Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync();
//                return View("MovieForm", model);
//            }

//            var movie = await _context.Movies.FindAsync(model.Id);

//            if (movie == null)
//                return NotFound();

//            var files = Request.Form.Files;

//            if (files.Any())
//            {
//                var poster = files.FirstOrDefault();

//                using var dataStream = new MemoryStream();
//                //نسخ محتوى الملف (الصورة اللي رفعها المستخدم) إلى MemoryStream في الذاكرة
//                await poster.CopyToAsync(dataStream);
//                // تأخذ كل محتويات dataStream وتحوّلها إلى مصفوفة يمكن تخزينها
//                model.Poster = dataStream.ToArray();

//                if (!_allowedExtenstions.Contains(Path.GetExtension(poster.FileName).ToLower()))
//                {
//                    model.Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync();
//                    ModelState.AddModelError("Poster", "Only .PNG, .JPG images are allowed!");
//                    return View("MovieForm", model);
//                }

//                if (poster.Length > _maxAllowedPosterSize)
//                {
//                    model.Genres = await _context.Genres.OrderBy(m => m.Name).ToListAsync();
//                    ModelState.AddModelError("Poster", "Poster cannot be more than 1 MB!");
//                    return View("MovieForm", model);
//                }

//                movie.Poster = model.Poster;
//            }

//            movie.Title = model.Title;
//            movie.GenreId = model.GenreId;
//            movie.Year = model.Year;
//            movie.Rate = model.Rate;
//            movie.Storeline = model.Storeline;

//            _context.SaveChanges();

//            _toastNotification.AddSuccessToastMessage("Movie updated successfully");
//            return RedirectToAction(nameof(Index));
//        }

//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//                return BadRequest();

//            var movie = await _context.Movies.Include(m => m.Genre).SingleOrDefaultAsync(m => m.Id == id);

//            if (movie == null)
//                return NotFound();

//            return View(movie);
//        }

//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//                return BadRequest();

//            var movie = await _context.Movies.FindAsync(id);

//            if (movie == null)
//                return NotFound();

//            _context.Movies.Remove(movie);
//            _context.SaveChanges();

//            return Ok();
//        }
//    }
//}