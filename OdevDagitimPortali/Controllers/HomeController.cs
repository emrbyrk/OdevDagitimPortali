// Controllers/HomeController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevDagitimPortali.Data;
using OdevDagitimPortali.Models;
using System.Diagnostics;

namespace OdevDagitimPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Kullanici> _userManager;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context,
            UserManager<Kullanici> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user?.IsAdmin == true)
                {
                    return RedirectToAction("Index", "Admin");
                }

                // Kullanıcıya atanmış ödevler
                var odevlerim = await _context.Odevler
                    .Where(o => o.KullaniciId == user.Id)
                    .OrderByDescending(o => o.OlusturmaTarihi)
                    .ToListAsync();

                ViewBag.Odevlerim = odevlerim;
            }

            return View();
        }

        [Authorize]
        public async Task<IActionResult> Odevlerim()
        {
            var user = await _userManager.GetUserAsync(User);
            var odevler = await _context.Odevler
                .Where(o => o.KullaniciId == user.Id)
                .OrderByDescending(o => o.OlusturmaTarihi)
                .ToListAsync();

            return View(odevler);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OdevDetay(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var odev = await _context.Odevler
                .FirstOrDefaultAsync(o => o.Id == id && o.KullaniciId == user.Id);

            if (odev == null)
                return NotFound();

            return View(odev);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdevTeslimEt(int id, string githubLinki)
        {
            var user = await _userManager.GetUserAsync(User);
            var odev = await _context.Odevler
                .FirstOrDefaultAsync(o => o.Id == id && o.KullaniciId == user.Id);

            if (odev == null)
                return NotFound();

            if (string.IsNullOrEmpty(githubLinki))
            {
                TempData["Error"] = "GitHub linki boş olamaz!";
                return RedirectToAction(nameof(OdevDetay), new { id });
            }

            // Süre kontrolü
            if (odev.TeslimTarihi < DateTime.Now)
            {
                TempData["Error"] = "Ödev teslim süresi dolmuş!";
                return RedirectToAction(nameof(OdevDetay), new { id });
            }

            odev.GithubLinki = githubLinki;
            odev.TeslimEdildi = true;
            odev.TeslimEdilmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Ödev başarıyla teslim edildi!";
            return RedirectToAction(nameof(Odevlerim));
        }

        [Authorize]
        public async Task<IActionResult> ProjeKonuSec()
        {
            var user = await _userManager.GetUserAsync(User);

            // Kullanıcının zaten bir konusu var mı kontrol et
            var mevcutKonu = await _context.ProjeKonulari
                .FirstOrDefaultAsync(p => p.AtananOgrenciNo == user.OgrenciNo);

            if (mevcutKonu != null)
            {
                ViewBag.SeciliKonu = mevcutKonu;
            }

            // Atanmamış konuları getir
            var konular = await _context.ProjeKonulari
                .Where(p => !p.Atanmis)
                .OrderBy(p => p.Konu)
                .ToListAsync();

            return View(konular);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KonuSec(int konuId)
        {
            var user = await _userManager.GetUserAsync(User);

            // Kullanıcının zaten bir konusu var mı kontrol et
            var mevcutKonu = await _context.ProjeKonulari
                .FirstOrDefaultAsync(p => p.AtananOgrenciNo == user.OgrenciNo);

            if (mevcutKonu != null)
            {
                TempData["Error"] = "Zaten bir proje konusu seçtiniz!";
                return RedirectToAction(nameof(ProjeKonuSec));
            }

            var konu = await _context.ProjeKonulari.FindAsync(konuId);

            if (konu != null && !konu.Atanmis)
            {
                konu.Atanmis = true;
                konu.AtananOgrenciNo = user.OgrenciNo;
                await _context.SaveChangesAsync();

                TempData["Success"] = "Proje konusu başarıyla seçildi!";
            }
            else
            {
                TempData["Error"] = "Bu konu artık müsait değil!";
            }

            return RedirectToAction(nameof(ProjeKonuSec));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}