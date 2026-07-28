using BDCLINICA2026.Data;
using BDCLINICA2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BDCLINICA2026.Controllers
{
    public class GuevaraController : Controller
    {
        private const int FilasPorPagina = 10;
        private readonly IClinicaRepository _repository;

        public GuevaraController(IClinicaRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ListarCitasAnio(int? year, int pagina = 1)
        {
            var anioConsulta = year ?? DateTime.Now.Year;
            var citas = _repository.ListarCitasAnio(anioConsulta).ToList();
            var totalRegistros = citas.Count;
            var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)FilasPorPagina);

            if (pagina < 1)
            {
                pagina = 1;
            }

            if (totalPaginas > 0 && pagina > totalPaginas)
            {
                pagina = totalPaginas;
            }

            var modelo = new CitasAnioPaginadoViewModel
            {
                Anio = anioConsulta,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                Citas = citas
                    .Skip((pagina - 1) * FilasPorPagina)
                    .Take(FilasPorPagina)
            };

            return View(modelo);
        }

        public IActionResult ListarMedicos()
        {
            return View(_repository.ListarMedicos());
        }

        public IActionResult EditarMedico(string codmed)
        {
            var medico = _repository.ListarMedicos()
                .FirstOrDefault(x => x.Codmed.Trim() == codmed.Trim());

            if (medico == null)
            {
                return NotFound();
            }

            CargarEspecialidades(medico.Codesp);
            return View(medico);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarMedico(Medicos medico)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Mensaje = _repository.EditarMedico(medico);
            }

            CargarEspecialidades(medico.Codesp);
            return View(medico);
        }

        private void CargarEspecialidades(string? codesp = null)
        {
            ViewBag.Especialidades = new SelectList(
                _repository.ListarEspecialidad(),
                "Codesp",
                "Nomesp",
                codesp);
        }
    }
}
