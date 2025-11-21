
namespace AokmMovies.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInMAnager;

        public AccountController
            (UserManager<ApplicationUser> _UserManager,
            SignInManager<ApplicationUser> _SignInMAnager)
        {
            userManager = _UserManager;
            signInMAnager = _SignInMAnager;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult AddAdmin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddAdmin(RegisterUserViewModel newUserVM)
        {
            if (ModelState.IsValid)
            {
                //create account لتمثيل المستخدم الجديد.
                ApplicationUser userModel = new ApplicationUser();
                userModel.UserName = newUserVM.UserName;
                userModel.Email = newUserVM.Email;
                userModel.PasswordHash = newUserVM.Password;
                userModel.Address = newUserVM.Address;
                userModel.DateOfBirth = newUserVM.DateOfBirth;

                // استخدام UserManager لإنشاء المستخدم في قاعدة البيانات وتوليد كلمة السر المشفرة داخليًا.
                IdentityResult result = await userManager.CreateAsync(userModel, newUserVM.Password);
                if (result.Succeeded == true)
                {
                    await userManager.AddToRoleAsync(userModel, "Admin");
                    //creat cookie
                    await signInMAnager.SignInAsync(userModel, false);
                    return RedirectToAction("Index", "Movies");
                }
                else
                {
                    foreach (var item in result.Errors)
                    {
                        ModelState.AddModelError("", item.Description);
                    }
                }

            }
            // إذا كان ModelState غير صحيح أو فشل التسجيل، يتم عرض نفس صفحة التسجيل مجددًا مع إعادة عرض البيانات المدخلة والأخطاء.
            return View(newUserVM);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel UserVm)
        {
            if (ModelState.IsValid)
            {
                // ابحث عن المستخدم حسب اسم المستخدم
                ApplicationUser userModel = await  userManager.FindByNameAsync(UserVm.UserName);
                if (userModel != null)
                {
                    // افحص كلمة المرور المدخلة مقابل الكلمة المخزنة في قاعدة البيانات
                    bool found =await  userManager.CheckPasswordAsync(userModel,UserVm.Password);
                    if (found)
                    {
                        List<Claim> Claims = new List<Claim>();
                        Claims.Add(new Claim("Address", userModel.Address));
                        Claims.Add(new Claim("DateOfBirth", userModel.Address));
                        await signInMAnager.SignInWithClaimsAsync
                            (userModel,UserVm.RememberMe, Claims);
                        return RedirectToAction("index", "Movies");
                    }
                }
                ModelState.AddModelError("", "Username and password invalid");
            }
            return View(UserVm);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // تستقبل newUserVM من نوع RegisterUserViewModel وهو يحتوي على بيانات المستخدم من الفورم.
        public async Task<IActionResult> Register(RegisterUserViewModel newUserVM)
        {
            // يعني كل الخصائص اللي عليها [Required] فيها قيمة )
            if (ModelState.IsValid)
            {
                //create account لتمثيل المستخدم الجديد.
                ApplicationUser userModel = new ApplicationUser();
                userModel.UserName= newUserVM.UserName;
                userModel.Email = newUserVM.Email;
                userModel.PasswordHash = newUserVM.Password;
                userModel.Address = newUserVM.Address;
                userModel.DateOfBirth = newUserVM.DateOfBirth;

                // استخدام UserManager لإنشاء المستخدم في قاعدة البيانات وتوليد كلمة السر المشفرة داخليًا.
                IdentityResult result =   await userManager.CreateAsync(userModel,newUserVM.Password);
                if (result.Succeeded == true)
                {
                    //creat cookie
                    await  signInMAnager.SignInAsync(userModel, false);
                    return RedirectToAction("Index", "Movies");
                }
                else
                {
                    foreach (var item in result.Errors)
                    {
                        ModelState.AddModelError("", item.Description);
                    }
                }

            }
            // إذا كان ModelState غير صحيح أو فشل التسجيل، يتم عرض نفس صفحة التسجيل مجددًا مع إعادة عرض البيانات المدخلة والأخطاء.
            return View(newUserVM);
        }
        public async Task<IActionResult> Logout()
        {
            await signInMAnager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
    }
}
