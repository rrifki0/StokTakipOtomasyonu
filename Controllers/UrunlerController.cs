using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokOtomasyonu.Data;
using StokOtomasyonu.Models;

namespace StokOtomasyonu.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrunlerController : ControllerBase
    {
        private readonly UygulamaDbContext _context;

        public UrunlerController(UygulamaDbContext context)
        {
            _context = context;
        }

        // 1. Tüm Ürünleri Kategorisiyle Birlikte Listeleme (GET: api/urunler)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Urun>>> GetUrunler()
        {
            // .Include(u => u.Kategori) diyerek C#'a "Ürünü getirirken bağlı olduğu kategoriyi de yanına kat" emrini veriyoruz.
            return await _context.Urunler.Include(u => u.Kategori).ToListAsync();
        }

        // 2. Ön Yüzdeki Dropdown Menüsü İçin Kategorileri Listeleme (GET: api/urunler/kategoriler)
        [HttpGet("kategoriler")]
        public async Task<ActionResult<IEnumerable<Kategori>>> GetKategoriler()
        {
            return await _context.Kategoriler.ToListAsync();
        }

        // 3. Yeni Ürün Ekleme (POST: api/urunler)
        [HttpPost]
        public async Task<ActionResult<Urun>> UrunEkle(Urun urun)
        {
            if (urun.StokMiktari <= 5)
            {
                urun.KritikStokMu = true;
            }

            _context.Urunler.Add(urun);
            await _context.SaveChangesAsync();

            // Eklenen ürünün kategorisini de doldurup öyle geri gönderelim ki ön yüz anlık görebilsin
            if (urun.KategoriId.HasValue)
            {
                urun.Kategori = await _context.Kategoriler.FindAsync(urun.KategoriId.Value);
            }

            return Ok(urun);
        }

        // 4. Ürün Güncelleme (PUT: api/urunler/1)
        [HttpPut("{id}")]
        public async Task<IActionResult> UrunGuncelle(int id, Urun urun)
        {
            if (id != urun.Id)
            {
                return BadRequest("ID uyuşmuyor reis!");
            }

            if (urun.StokMiktari <= 5)
            {
                urun.KritikStokMu = true;
            }
            else
            {
                urun.KritikStokMu = false;
            }

            _context.Entry(urun).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Ürün başarıyla güncellendi!", guncelUrun = urun });
        }

        // 5. Ürün Silme (DELETE: api/urunler/1)
        [HttpDelete("{id}")]
        public async Task<IActionResult> UrunSil(int id)
        {
            var urun = await _context.Urunler.FindAsync(id);
            if (urun == null)
            {
                return NotFound("Böyle bir ürün bulunamadı kral.");
            }

            _context.Urunler.Remove(urun);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = $"{urun.Ad} başarıyla depodan silindi!" });
        }

        // 6. Dashboard İstatistikleri (GET: api/urunler/istatistikler)
        [HttpGet("istatistikler")]
        public async Task<IActionResult> GetIstatistikler()
        {
            var urunler = await _context.Urunler.ToListAsync();

            var toplamCesit = urunler.Count;
            var toplamDeger = urunler.Sum(u => u.Fiyat * u.StokMiktari);
            var kritikStokSayisi = urunler.Count(u => u.KritikStokMu);

            return Ok(new { toplamCesit, toplamDeger, kritikStokSayisi });
        }
    }
}