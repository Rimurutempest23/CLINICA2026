namespace BDCLINICA2026.Models
{
    public class CitasAnio
    {
        public int NroCita { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Pago { get; set; }
        public string Nompac { get; set; } = string.Empty;
        public string Nommed { get; set; } = string.Empty;
    }
}
