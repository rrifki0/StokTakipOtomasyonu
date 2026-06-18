namespace StokOtomasyonu.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public int StokMiktari { get; set; }
        public bool KritikStokMu { get; set; }

        // Veritabanı İlişki Köprüsü (Foreign Key)
        public int? KategoriId { get; set; }
        public Kategori? Kategori { get; set; }
    }
}