using Microsoft.AspNetCore.Identity;

namespace OdevDagitimPortali.Models
{
    public class Kullanici : IdentityUser
    {
        public string AdSoyad { get; set; } = string.Empty;
        public string? OgrenciNo { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool IsAdmin { get; set; } = false;

        // Şube bilgisi - YENİ
        public int? SubeId { get; set; }

        // Navigation Properties
        public virtual ICollection<Odev> Odevler { get; set; } = new List<Odev>();
        public virtual Sube? Sube { get; set; }
    }
}