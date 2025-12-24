using System.ComponentModel.DataAnnotations;

namespace OdevDagitimPortali.Models
{
    public class Odev
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık gereklidir")]
        [StringLength(200)]
        [Display(Name = "Ödev Başlığı")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama gereklidir")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Oluşturma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Teslim tarihi gereklidir")]
        [Display(Name = "Son Teslim Tarihi")]
        public DateTime TeslimTarihi { get; set; }

        [Display(Name = "Aktif")]
        public bool Aktif { get; set; } = true;

        // Foreign Keys
        public string? KullaniciId { get; set; }
        public int? SubeId { get; set; }  // YENİ

        // Navigation Properties
        public virtual Kullanici? Kullanici { get; set; }
        public virtual Sube? Sube { get; set; }  // YENİ

        // Teslim bilgileri
        [Display(Name = "GitHub Linki")]
        public string? GithubLinki { get; set; }

        [Display(Name = "Teslim Tarihi")]
        public DateTime? TeslimEdilmeTarihi { get; set; }

        [Display(Name = "Teslim Edildi mi?")]
        public bool TeslimEdildi { get; set; } = false;
    }
}