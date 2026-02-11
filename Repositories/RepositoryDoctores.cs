using Microsoft.EntityFrameworkCore;
using MvcProceduresEF.Data;
using MvcProceduresEF.Models;
using System.Data;
using System.Data.Common;

namespace MvcProceduresEF.Repositories
{
    #region PROCEDURES
    //create procedure SP_ESPECIALIDADES
    //as
    // select distinct ESPECIALIDAD from DOCTOR
    //go

    //create procedure SP_DOCTORES_ESPECIALIDAD
    //(@especialidad nvarchar(50))
    //as
    // select* from DOCTOR where ESPECIALIDAD = @especialidad
    //go

    //create procedure SP_UPDATE_SALARIO_ESPECIALIDAD
    //(
    //    @especialidad nvarchar(50),
    //    @incremento int
    //)
    //as
    // update DOCTOR set SALARIO = SALARIO + @incremento where ESPECIALIDAD = @especialidad
    //go
    #endregion

    public class RepositoryDoctores
    {
        private EnfermosContext context;

        public RepositoryDoctores(EnfermosContext context)
        {
            this.context = context;
        }

        // Obtener todas las especialidades (Stored Procedure)
        public async Task<List<string>> GetEspecialidadesAsync()
        {
            using (DbCommand com = this.context.Database.GetDbConnection().CreateCommand())
            {
                string sql = "SP_ESPECIALIDADES";
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = sql;

                await com.Connection.OpenAsync();
                DbDataReader reader = await com.ExecuteReaderAsync();

                List<string> especialidades = new List<string>();

                while (reader.Read())
                {
                    especialidades.Add(reader["ESPECIALIDAD"].ToString());
                }

                await reader.CloseAsync();
                await com.Connection.CloseAsync();

                return especialidades;
            }
        }

        // Obtener doctores por especialidad (Stored Procedure)
        public async Task<List<Doctor>> GetDoctoresByEspecialidadAsync(string especialidad)
        {
            using (DbCommand com = this.context.Database.GetDbConnection().CreateCommand())
            {
                string sql = "SP_DOCTORES_ESPECIALIDAD";
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = sql;

                DbParameter pamEspecialidad = com.CreateParameter();
                pamEspecialidad.ParameterName = "@especialidad";
                pamEspecialidad.Value = especialidad;
                pamEspecialidad.DbType = DbType.String;
                com.Parameters.Add(pamEspecialidad);

                await com.Connection.OpenAsync();
                DbDataReader reader = await com.ExecuteReaderAsync();

                List<Doctor> doctores = new List<Doctor>();

                while (reader.Read())
                {
                    Doctor doctor = new Doctor
                    {
                        HospitalCod = int.Parse(reader["HOSPITAL_COD"].ToString()),
                        DoctorNo = int.Parse(reader["DOCTOR_NO"].ToString()),
                        Apellido = reader["APELLIDO"].ToString(),
                        Especialidad = reader["ESPECIALIDAD"].ToString(),
                        Salario = int.Parse(reader["SALARIO"].ToString())
                    };
                    doctores.Add(doctor);
                }

                await reader.CloseAsync();
                await com.Connection.CloseAsync();

                return doctores;
            }
        }

        // Incrementar salario por especialidad (Stored Procedure)
        public async Task UpdateSalarioProcedureAsync(string especialidad, int incremento)
        {
            using (DbCommand com = this.context.Database.GetDbConnection().CreateCommand())
            {
                string sql = "SP_UPDATE_SALARIO_ESPECIALIDAD";
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = sql;

                DbParameter pamEspecialidad = com.CreateParameter();
                pamEspecialidad.ParameterName = "@especialidad";
                pamEspecialidad.Value = especialidad;
                pamEspecialidad.DbType = DbType.String;
                com.Parameters.Add(pamEspecialidad);

                DbParameter pamIncremento = com.CreateParameter();
                pamIncremento.ParameterName = "@incremento";
                pamIncremento.Value = incremento;
                pamIncremento.DbType = DbType.Int32;
                com.Parameters.Add(pamIncremento);

                await com.Connection.OpenAsync();
                await com.ExecuteNonQueryAsync();
                await com.Connection.CloseAsync();
            }
        }

        // Incrementar salario por especialidad (Entity Framework)
        public async Task UpdateSalarioEntityFrameworkAsync(string especialidad, int incremento)
        {
            List<Doctor> doctores = await this.context.Doctores
                .Where(x => x.Especialidad == especialidad)
                .ToListAsync();

            foreach (Doctor doctor in doctores)
            {
                doctor.Salario += incremento;
            }

            await this.context.SaveChangesAsync();
        }
    }
}