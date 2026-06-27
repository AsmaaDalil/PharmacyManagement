using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
namespace PharmacyManagement.Controllers
{
    [Authorize(Roles = "User")]
    public class ShopController : Controller
    {
        
            private readonly AppDbContext _db;

            public ShopController(AppDbContext db)
            {
                _db = db;
            }

        // عرض كل الأدوية
        public async Task<IActionResult> Index()
        {
            var medicines = await _db.Medicines.ToListAsync();
            return View(medicines);
        }

        // عرض تفاصيل دواء معين (اختياري)
        public async Task<IActionResult> Details(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null) return NotFound();
            return View(medicine);
        }
    }
}
