using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OdevDagitimPortali.Data;
using OdevDagitimPortali.Models;
using Microsoft.AspNetCore.Authorization;

namespace OdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Kullanici> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<Kullanici> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // BU KISIM EKLENDİ: Admin ana sayfasına gelindiğinde otomatik olarak Ödevler listesine yönlendirir.
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Odevler));
        }

        public async Task<IActionResult> Odevler()
        {
            var odevler = await _context.Odevler
                .Include(o => o.Kullanici)
                .OrderByDescending(o => o.OlusturmaTarihi)
                .ToListAsync();
            return View(odevler);
        }

        public IActionResult OdevEkle()
        {
            ViewBag.Subeler = _context.Subeler.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdevEkle(Odev odev)
        {
            if (ModelState.IsValid)
            {
                odev.OlusturmaTarihi = DateTime.Now;

                // Şubeye göre öğrencileri al
                IEnumerable<Kullanici> ogrenciler;

                if (odev.SubeId.HasValue)
                {
                    // Belirli şubedeki kullanıcıları çek
                    var tumKullanicilar = await _context.Users
                        .Where(u => u.SubeId == odev.SubeId)
                        .ToListAsync();

                    // Sadece 'Ogrenci' rolünde olanları ayıkla
                    var ogrenciRoles = await _userManager.GetUsersInRoleAsync("Ogrenci");
                    ogrenciler = tumKullanicilar.Where(u => ogrenciRoles.Any(r => r.Id == u.Id));
                }
                else
                {
                    // Şube seçilmediyse tüm öğrencilere gönder
                    ogrenciler = await _userManager.GetUsersInRoleAsync("Ogrenci");
                }

                if (!ogrenciler.Any())
                {
                    TempData["Warning"] = "Seçili şubede öğrenci bulunamadı!";
                }
                else
                {
                    // Her öğrenci için yeni bir ödev satırı oluştur
                    foreach (var ogrenci in ogrenciler)
                    {
                        var yeniOdev = new Odev
                        {
                            Baslik = odev.Baslik,
                            Aciklama = odev.Aciklama,
                            OlusturmaTarihi = odev.OlusturmaTarihi,
                            TeslimTarihi = odev.TeslimTarihi,
                            Aktif = odev.Aktif,
                            KullaniciId = ogrenci.Id,
                            SubeId = odev.SubeId,
                            TeslimEdildi = false,
                            GithubLinki = odev.GithubLinki
                        };
                        _context.Odevler.Add(yeniOdev);
                    }

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Ödev başarıyla oluşturuldu ve tüm öğrencilere atandı.";
                    return RedirectToAction(nameof(Odevler));
                }
            }

            ViewBag.Subeler = _context.Subeler.ToList();
            return View(odev);
        }

        public async Task<IActionResult> OdevDuzenle(int? id)
        {
            if (id == null) return NotFound();
            var odev = await _context.Odevler.FindAsync(id);
            if (odev == null) return NotFound();
            return View(odev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdevDuzenle(int id, Odev odev)
        {
            if (id != odev.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(odev);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OdevExists(odev.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Odevler));
            }
            return View(odev);
        }

        [HttpPost]
        public async Task<JsonResult> OdevSil(int id)
        {
            var odev = await _context.Odevler.FindAsync(id);
            if (odev != null)
            {
                _context.Odevler.Remove(odev);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Ödev başarıyla silindi." });
            }
            return Json(new { success = false, message = "Ödev bulunamadı!" });
        }

        private bool OdevExists(int id)
        {
            return _context.Odevler.Any(e => e.Id == id);
        }
    }
}