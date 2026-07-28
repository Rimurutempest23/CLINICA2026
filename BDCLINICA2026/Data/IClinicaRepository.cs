using BDCLINICA2026.Models;

namespace BDCLINICA2026.Data
{
    public interface IClinicaRepository
    {
        IEnumerable<CitasAnio> ListarCitasAnio(int year);
        IEnumerable<Especialidad> ListarEspecialidad();
        IEnumerable<Medicos> ListarMedicos();
        string EditarMedico(Medicos medico);
    }
}
