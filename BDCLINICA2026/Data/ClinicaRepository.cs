using BDCLINICA2026.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BDCLINICA2026.Data
{
    public class ClinicaRepository : IClinicaRepository
    {
        private readonly string _connectionString;

        public ClinicaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicaConnection")
                ?? throw new InvalidOperationException("No se encontro la cadena de conexion ClinicaConnection.");
        }

        public IEnumerable<CitasAnio> ListarCitasAnio(int year)
        {
            var listado = new List<CitasAnio>();

            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_ListarCitasPorAnio", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@year", year);

            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                listado.Add(new CitasAnio
                {
                    NroCita = dr.GetInt32(dr.GetOrdinal("nro_cita")),
                    Fecha = dr.GetDateTime(dr.GetOrdinal("fecha")),
                    Pago = dr.GetDecimal(dr.GetOrdinal("pago")),
                    Nompac = dr.GetString(dr.GetOrdinal("nompac")),
                    Nommed = dr.GetString(dr.GetOrdinal("nommed"))
                });
            }

            return listado;
        }

        public IEnumerable<Especialidad> ListarEspecialidad()
        {
            var listado = new List<Especialidad>();

            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_ListarEspecialidad", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                listado.Add(new Especialidad
                {
                    Codesp = dr.GetString(dr.GetOrdinal("codesp")),
                    Nomesp = dr.GetString(dr.GetOrdinal("nomesp"))
                });
            }

            return listado;
        }

        public IEnumerable<Medicos> ListarMedicos()
        {
            var listado = new List<Medicos>();

            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_ListarMedicos", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                listado.Add(new Medicos
                {
                    Codmed = dr.GetString(dr.GetOrdinal("codmed")),
                    Codesp = dr.GetString(dr.GetOrdinal("codesp")),
                    Nomesp = dr.GetString(dr.GetOrdinal("nomesp")),
                    Nommed = dr.GetString(dr.GetOrdinal("nommed")),
                    AnioColegio = dr.GetInt32(dr.GetOrdinal("anio_colegio")),
                    Coddis = dr.GetString(dr.GetOrdinal("coddis")),
                    Estado = dr.GetInt32(dr.GetOrdinal("estado"))
                });
            }

            return listado;
        }

        public string EditarMedico(Medicos medico)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_EditarMedico", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@codmed", medico.Codmed);
            cmd.Parameters.AddWithValue("@codesp", medico.Codesp);
            cmd.Parameters.AddWithValue("@nommed", medico.Nommed);
            cmd.Parameters.AddWithValue("@anio_colegio", medico.AnioColegio);
            cmd.Parameters.AddWithValue("@coddis", medico.Coddis);

            cn.Open();
            var filas = cmd.ExecuteNonQuery();

            return filas > 0
                ? "Medico actualizado correctamente."
                : "No se encontro el medico seleccionado.";
        }
    }
}
