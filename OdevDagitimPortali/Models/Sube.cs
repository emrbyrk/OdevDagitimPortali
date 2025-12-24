using System.ComponentModel.DataAnnotations;

namespace OdevDagitimPortali.Models
{
    public class Sube
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Şube adı gereklidir")]
        [StringLength(100)]
        [Display(Name = "Şube Adı")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Aktif")]
        public bool Aktif { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<Kullanici> Ogrenciler { get; set; } = new List<Kullanici>();
        public virtual ICollection<Odev> Odevler { get; set; } = new List<Odev>();
    }
}