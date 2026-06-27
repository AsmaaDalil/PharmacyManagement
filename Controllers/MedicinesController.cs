using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyManagement.Data;
using PharmacyManagement.Models;

namespace PharmacyManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MedicinesController : Controller
    {
        private readonly AppDbContext _db;

        public MedicinesController(AppDbContext db)
        {
            _db = db;
        }

        // عرض قائمة الأدوية
        public async Task<IActionResult> Index()
        {
            var medicines = await _db.Medicines.ToListAsync();
            return View(medicines);
        }

        // عرض نموذج إضافة دواء
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // إضافة دواء جديد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicine medicine)
        {
            if (ModelState.IsValid)
            {
                await _db.Medicines.AddAsync(medicine);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(medicine);
        }

        // عرض تفاصيل دواء
        public async Task<IActionResult> Details(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return NotFound();
            }
            return View(medicine);
        }

        // عرض نموذج تعديل دواء
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return NotFound();
            }
            return View(medicine);
        }

        // تعديل دواء
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicine medicine)
        {
            if (id != medicine.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(medicine);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicineExists(medicine.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(medicine);
        }

        // عرض نموذج حذف دواء
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return NotFound();
            }
            return View(medicine);
        }

        // حذف دواء
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine != null)
            {
                _db.Medicines.Remove(medicine);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // لوحة الصلاحية
        public async Task<IActionResult> ExpiryDashboard()
        {
            var today = DateTime.Today;
            var expired = await _db.Medicines.Where(m => m.ExpiryDate < today).ToListAsync();
            var expiringSoon = await _db.Medicines
                .Where(m => m.ExpiryDate >= today && m.ExpiryDate <= today.AddDays(30))
                .ToListAsync();

            ViewBag.Expired = expired;
            ViewBag.ExpiringSoon = expiringSoon;
            return View();
        }

        private bool MedicineExists(int id)
        {
            return _db.Medicines.Any(e => e.Id == id);
        }

    }
}
