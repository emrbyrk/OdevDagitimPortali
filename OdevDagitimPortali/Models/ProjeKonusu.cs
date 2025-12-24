using System.ComponentModel.DataAnnotations;

namespace OdevDagitimPortali.Models
{
    public class ProjeKonusu
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Konu alanı gereklidir")]
        [StringLength(300, ErrorMessage = "Konu en fazla 300 karakter olabilir")]
        [Display(Name = "Proje Konusu")]
        public string Konu { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        public bool Atanmis { get; set; } = false;

        public string? AtananOgrenciNo { get; set; }

        public DateTime EklemeTarihi { get; set; } = DateTime.Now;
    }
}