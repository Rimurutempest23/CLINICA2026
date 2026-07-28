namespace BDCLINICA2026.Models
{
    public class CitasAnioPaginadoViewModel
    {
        public IEnumerable<CitasAnio> Citas { get; set; } = new List<CitasAnio>();
        public int Anio { get; set; }
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
        public int TotalRegistros { get; set; }

        public bool TienePaginaAnterior => PaginaActual > 1;
        public bool TienePaginaSiguiente => PaginaActual < TotalPaginas;
    }
}
