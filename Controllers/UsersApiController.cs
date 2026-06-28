
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyManagement.Models;


namespace PharmacyManagement.Controllers
{
    [Route("api/Users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersApiController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersApiController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: api/users - جلب كل المستخدمين
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userManager.Users.ToListAsync();
            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new
                {
                    user.Id,
                    user.FullName,
                    user.Email,
                    user.UserName,
                    Roles = roles
                });
            }

            return Ok(result);
        }

        // GET: api/users/5 - جلب مستخدم معين
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound(new { message = "المستخدم غير موجود" });

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.UserName,
                Roles = roles
            });
        }

        // POST: api/users - إضافة مستخدم جديد
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserApiModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }

            // إضافة الدور
            var role = string.IsNullOrEmpty(model.Role) ? "User" : model.Role;
            await _userManager.AddToRoleAsync(user, role);

            return CreatedAtAction(nameof(Get), new { id = user.Id }, new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.UserName,
                Role = role
            });
        }

        // PUT: api/users/5 - تعديل مستخدم
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateUserApiModel model)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound(new { message = "المستخدم غير موجود" });

            // تحديث المعلومات
            user.FullName = model.FullName ?? user.FullName;
            user.Email = model.Email ?? user.Email;
            user.UserName = model.Email ?? user.UserName;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }

            // تغيير كلمة المرور إذا وجدت
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                if (!resetResult.Succeeded)
                {
                    return BadRequest(new { errors = resetResult.Errors.Select(e => e.Description) });
                }
            }

            // تحديث الدور
            if (!string.IsNullOrEmpty(model.Role))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            return NoContent();
        }

        // DELETE: api/users/5 - حذف مستخدم
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound(new { message = "المستخدم غير موجود" });

            // منع حذف المدير الرئيسي
            if (user.Email == "admin@pharmacy.com")
                return BadRequest(new { message = "لا يمكن حذف المدير الرئيسي" });

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }

            return NoContent();
        }
    }

    // Models خاصة بالـ API
    public class CreateUserApiModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? Role { get; set; }
    }

    public class UpdateUserApiModel
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? NewPassword { get; set; }
        public string? Role { get; set; }
    }
}

