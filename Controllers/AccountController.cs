using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using PharmacyManagement.Models;

namespace PharmacyManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(AppUser model, string password)
        {
            try
            {
                Console.WriteLine("===== بدء عملية التسجيل =====");
                Console.WriteLine($"البريد الإلكتروني: {model.Email}");
                Console.WriteLine($"الاسم الكامل: {model.FullName}");
                Console.WriteLine($"كلمة المرور: {password}");

                if (ModelState.IsValid)
                {
                    var user = new AppUser
                    {
                        UserName = model.Email,
                        Email = model.Email,
                        FullName = model.FullName
                    };

                    var result = await _userManager.CreateAsync(user, password);
                    Console.WriteLine($"نتيجة إنشاء المستخدم: {result.Succeeded}");

                    if (result.Succeeded)
                    {
                        Console.WriteLine("✅ تم إنشاء المستخدم بنجاح");

                        // تأكد من وجود دور "User"
                        if (!await _roleManager.RoleExistsAsync("User"))
                        {
                            Console.WriteLine("⚠️ دور User غير موجود، جاري الإنشاء...");
                            await _roleManager.CreateAsync(new IdentityRole("User"));
                            Console.WriteLine("✅ تم إنشاء دور User");
                        }

                        await _userManager.AddToRoleAsync(user, "User");
                        Console.WriteLine("✅ تم إضافة المستخدم لدور User");

                        await _signInManager.SignInAsync(user, isPersistent: false);
                        Console.WriteLine("✅ تم تسجيل الدخول تلقائياً");

                        return RedirectToAction("Index", "Home");
                    }

                    Console.WriteLine("❌ فشل إنشاء المستخدم:");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"   - {error.Description}");
                        ModelState.AddModelError("", error.Description);
                    }
                }
                else
                {
                    Console.WriteLine("❌ ModelState غير صالح:");
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine($"   - {error.ErrorMessage}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ استثناء: {ex.Message}");
                Console.WriteLine($"معلومات الاستثناء: {ex.StackTrace}");
                ModelState.AddModelError("", $"خطأ: {ex.Message}");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                Console.WriteLine("===== محاولة تسجيل دخول =====");
                Console.WriteLine($"البريد الإلكتروني: {email}");

                var result = await _signInManager.PasswordSignInAsync(email, password, false, false);
                Console.WriteLine($"نتيجة تسجيل الدخول: {result.Succeeded}");

                if (result.Succeeded)
                {
                    Console.WriteLine("✅ تم تسجيل الدخول بنجاح");
                    return RedirectToAction("Index", "Home");
                }

                Console.WriteLine("❌ فشل تسجيل الدخول");
                ModelState.AddModelError("", "❌ البريد الإلكتروني أو كلمة المرور غير صحيحة");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ استثناء في تسجيل الدخول: {ex.Message}");
                ModelState.AddModelError("", $"خطأ: {ex.Message}");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}