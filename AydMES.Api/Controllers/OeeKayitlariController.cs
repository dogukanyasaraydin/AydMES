using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AydMES.Api.Models;
using AydMES.Models;

namespace AydMES.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OeeKayitlariController : ControllerBase
    {
        private readonly MesDbContext _context;

        public OeeKayitlariController(MesDbContext context)
        {
            _context = context;
        }

        // GET: api/OeeKayitlari
        [HttpGet]
        public async Task<ActionResult> GetOeeKayitlari()
        {
            // Elle girilen kayıtlar + bugün için kaydı olmayan her makinenin anlık (canlı) değeri birlikte döner.
            // Böylece tek bir kayıt eklemek diğer makineleri listeden düşürmez.
            var bugun = DateTime.Now.ToString("yyyy-MM-dd");
            var kayitlar = await _context.OeeKayitlari.AsNoTracking().ToListAsync();
            var bugunKaydiOlanlar = kayitlar
                .Where(k => k.Tarih != null && k.Tarih.StartsWith(bugun))
                .Select(k => k.MakineKod)
                .ToHashSet();
            var makineler = await _context.Makineler.AsNoTracking().OrderBy(m => m.Kod).ToListAsync();

            var sonuc = kayitlar
                .Select(k => new OeeSatiri(k.Id, k.MakineKod, k.Kullanilabilirlik, k.Performans, k.Kalite, k.GenelOee, k.Tarih, false))
                .Concat(makineler
                    .Where(m => !bugunKaydiOlanlar.Contains(m.Kod))
                    .Select(m => CanliHesapla(m, bugun)));
            return Ok(sonuc);
        }

        private static OeeSatiri CanliHesapla(Makine m, string bugun)
        {
            bool isCalisiyor = m.Durum == "Çalışıyor";
            bool isBakim = m.Durum == "Bakımda";

            double kullanilabilirlik = isCalisiyor ? 95.0 : (isBakim ? 0.0 : 85.0);
            double performans = m.VurusSayisi > 0
                ? Math.Min(99.0, Math.Max(70.0, 75.0 + (m.VurusSayisi % 24)))
                : 0.0;
            double kalite = m.VurusSayisi > 0
                ? Math.Round((double)(m.VurusSayisi - (m.HataliAdet ?? 0)) / m.VurusSayisi * 100, 1)
                : 100.0;
            double oee = Math.Round((kullanilabilirlik * performans * kalite) / 10000, 1);

            return new OeeSatiri(m.Id, m.Kod, kullanilabilirlik, performans, kalite, oee, bugun, true);
        }

        // POST: api/OeeKayitlari
        [HttpPost]
        public async Task<ActionResult<OeeKaydi>> PostOeeKaydi(OeeKaydi oeeKaydi)
        {
            if (string.IsNullOrWhiteSpace(oeeKaydi.MakineKod)) return BadRequest(new { message = "Makine kodu zorunludur." });
            oeeKaydi.Id = 0; // Id'yi veritabanı belirler
            if (string.IsNullOrWhiteSpace(oeeKaydi.Tarih)) oeeKaydi.Tarih = DateTime.Now.ToString("yyyy-MM-dd");

            _context.OeeKayitlari.Add(oeeKaydi);
            await _context.SaveChangesAsync();
            return Ok(oeeKaydi);
        }
    }

    /// <param name="Canli">true: makinenin anlık verisinden hesaplandı; false: elle girilmiş kayıt.</param>
    public record OeeSatiri(int Id, string? MakineKod, double Kullanilabilirlik, double Performans, double Kalite, double GenelOee, string? Tarih, bool Canli);
}
