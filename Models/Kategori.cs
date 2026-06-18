using System.Text.Json.Serialization;

namespace StokOtomasyonu.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;

        // Bir kategoride birden fazla ürün olabilir (1-to-Many İlişki)
        [JsonIgnore] // Sonsuz döngüye girmemesi için API bunu gizlesin
        public List<Urun> Urunler { get; set; } = new List<Urun>();
    }
}   