using System.ComponentModel.DataAnnotations;

namespace BDCLINICA2026.Models
{
    public class Medicos
    {
        [Required]
        [StringLength(5)]
        public string Codmed { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        public string Codesp { get; set; } = string.Empty;

        public string Nomesp { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string Nommed { get; set; } = string.Empty;

        [Display(Name = "Anio Colegio")]
        public int AnioColegio { get; set; }

        [Required]
        [StringLength(3)]
        public string Coddis { get; set; } = string.Empty;

        public int Estado { get; set; }
    }
}
