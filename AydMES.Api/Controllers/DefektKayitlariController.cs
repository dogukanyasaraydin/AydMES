using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AydMES.Api.Models;

namespace AydMES.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefektKayitlariController : ControllerBase
    {
        private readonly MesDbContext _context;

        public DefektKayitlariController(MesDbContext context)
        {
            _context = context;
        }

        // GET: api/DefektKayitlari
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DefektKaydi>>> GetDefektKayitlari()
        {
            return await _context.DefektKayitlari.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DefektKaydi>> GetDefektKaydi(int id)
        {
            var kayit = await _context.DefektKayitlari.FindAsync(id);
            if (kayit == null) return NotFound();
            return kayit;
        }

        // POST: api/DefektKayitlari
        [HttpPost]
        public async Task<ActionResult<DefektKaydi>> PostDefektKaydi(DefektKaydi defektKaydi)
        {
            if (string.IsNullOrWhiteSpace(defektKaydi.DefektTuru) || string.IsNullOrWhiteSpace(defektKaydi.MakineKod)) return BadRequest(new { message = "Defekt türü ve makine kodu zorunludur." });
            defektKaydi.Id = 0; // Id'yi veritabanı belirler
            if (string.IsNullOrWhiteSpace(defektKaydi.Tarih)) defektKaydi.Tarih = DateTime.Now.ToString("yyyy-MM-dd");

            _context.DefektKayitlari.Add(defektKaydi);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDefektKaydi), new { id = defektKaydi.Id }, defektKaydi);
        }

        // PUT: api/DefektKayitlari/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDefektKaydi(int id, [FromBody] DefektGuncelleIstek model)
        {
            var mevcuted = await _context.DefektKayitlari.FindAsync(id);
            if (mevcuted == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(model.DefektTuru)) mevcuted.DefektTuru = model.DefektTuru;
            if (model.Adet.HasValue) mevcuted.Adet = model.Adet.Value; // 0 da geçerli bir değerdir
            if (!string.IsNullOrEmpty(model.MakineKod)) mevcuted.MakineKod = model.MakineKod;
            if (!string.IsNullOrEmpty(model.Oran)) mevcuted.Oran = model.Oran;

            await _context.SaveChangesAsync();
            return Ok(mevcuted);
        }

        // DELETE: api/DefektKayitlari/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDefektKaydi(int id)
        {
            var defekt = await _context.DefektKayitlari.FindAsync(id);
            if (defekt == null)
            {
                return NotFound();
            }

            _context.DefektKayitlari.Remove(defekt);
            await _context.SaveChangesAsync();
            return Ok(new { mesaj = "Defekt kaydı silindi" });
        }
    }

    /// <summary>Kısmi güncelleme: gönderilmeyen alanlar (null) değişmez.</summary>
    public class DefektGuncelleIstek
    {
        [MetinSiniri(100)] public string? DefektTuru { get; set; }
        [Range(0, 10_000_000, ErrorMessage = "{0} 0 ile 10.000.000 arasında olmalıdır.")] public int? Adet { get; set; }
        [MetinSiniri(50)] public string? MakineKod { get; set; }
        [MetinSiniri(20)] public string? Oran { get; set; }
    }
}
