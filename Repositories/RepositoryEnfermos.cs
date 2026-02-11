using Microsoft.EntityFrameworkCore;
using MvcProceduresEF.Data;
using MvcProceduresEF.Models;
using System.Data;
using System.Data.Common;

namespace MvcProceduresEF.Repositories
{
    #region PROCEDURES
    //create procedure SP_ALL_ENFERMOS
    //as
    // select* from ENFERMO
    //go

    //create procedure SP_FIND_ENFERMO
    //(@inscripcion nvarchar(50))
    //as
    // select* from ENFERMO where INSCRIPCION = @inscripcion
    //go

    //create procedure SP_DELETE_ENFERMO
    //(@inscripcion nvarchar(50))
    //as
    // delete from ENFERMO where INSCRIPCION = @inscripcion
    //go

    //create procedure SP_INSERT_ENFERMO
    //(
    //    @apellido nvarchar(100),
    //    @direccion nvarchar(200),
    //    @fecha_nac datetime,
    //    @genero nvarchar(1),
    //    @nss nvarchar(50)
    //)
    //as
    //begin
    //    declare @inscripcion nvarchar(50)
    //    declare @max_inscripcion int
    //    
    //    select @max_inscripcion = ISNULL(MAX(CAST(INSCRIPCION as int)), 0)
    //    from ENFERMO
    //    where ISNUMERIC(INSCRIPCION) = 1
    //    
    //    set @inscripcion = CAST(@max_inscripcion + 1 as nvarchar(50))
    //    
    //    insert into ENFERMO (INSCRIPCION, APELLIDO, DIRECCION, FECHA_NAC, S, NSS)
    //    values (@inscripcion, @apellido, @direccion, @fecha_nac, @genero, @nss)
    //    
    //    select @inscripcion as INSCRIPCION
    //end
    //go
    #endregion

    public class RepositoryEnfermos
    {
        private EnfermosContext context;

        public RepositoryEnfermos(EnfermosContext context)
        {
            this.context = context;
        }

        public async Task<List<Enfermo>> GetEnfermosAsync()
        {
            using (DbCommand com = this.context.Database.GetDbConnection().CreateCommand())
            {
                string sql = "SP_ALL_ENFERMOS";
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = sql;

                await com.Connection.OpenAsync();

                DbDataReader reader = await com.ExecuteReaderAsync();

                List<Enfermo> enfermos = new List<Enfermo>();

                while (reader.Read())
                {
                    Enfermo enfermo = new Enfermo
                    {
                        Inscripcion = reader["INSCRIPCION"].ToString(),
                        Apellido = reader["APELLIDO"].ToString(),
                        Direccion = reader["DIRECCION"].ToString(),
                        FechaNacimiento = DateTime.Parse(reader["FECHA_NAC"].ToString()),
                        Genero = reader["S"].ToString(),
                        Nss = reader["NSS"].ToString()
                    };
                    enfermos.Add(enfermo);
                }

                await reader.CloseAsync();
                await com.Connection.CloseAsync();

                return enfermos;
            }
        }

        public async Task<Enfermo> FindEnfermoAsync(string inscripcion)
        {
            using (DbCommand com = this.context.Database.GetDbConnection().CreateCommand())
            {
                string sql = "SP_FIND_ENFERMO";
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = sql;
                DbParameter pamInscripcion = com.CreateParameter();
                pamInscripcion.ParameterName = "@inscripcion";
                pamInscripcion.Value = inscripcion;
                pamInscripcion.DbType = DbType.String;
                com.Parameters.Add(pamInscripcion);
                await com.Connection.OpenAsync();
                DbDataReader reader = await com.ExecuteReaderAsync();
                Enfermo enfermo = null;
                if (reader.Read())
                {
                    enfermo = new Enfermo
                    {
                        Inscripcion = reader["INSCRIPCION"].ToString(),
                        Apellido = reader["APELLIDO"].ToString(),
                        Direccion = reader["DIRECCION"].ToString(),
                        FechaNacimiento = DateTime.Parse(reader["FECHA_NAC"].ToString()),
                        Genero = reader["S"].ToString(),
                        Nss = reader["NSS"].ToString()
                    };
                }
                await reader.CloseAsync();
                await com.Connection.CloseAsync();
                return enfermo;
            }
        }

        public async Task DeleteEnfermoAsync(string inscripcion)
        {
            using (DbCommand com = this.context.Database.GetDbConnection().CreateCommand())
            {
                string sql = "SP_DELETE_ENFERMO";
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = sql;
                DbParameter pamInscripcion = com.CreateParameter();
                pamInscripcion.ParameterName = "@inscripcion";
                pamInscripcion.Value = inscripcion;
                pamInscripcion.DbType = DbType.String;
                com.Parameters.Add(pamInscripcion);
                await com.Connection.OpenAsync();
                await com.ExecuteNonQueryAsync();
                await com.Connection.CloseAsync();
            }
        }

        public async Task DeleteEnfermoRawAsync(string inscripcion)
        {
            string sql = "DELETE FROM ENFERMO WHERE INSCRIPCION = @inscripcion";
            DbParameter pamInscripcion = this.context.Database.GetDbConnection().CreateCommand().CreateParameter();
            pamInscripcion.ParameterName = "@inscripcion";
            pamInscripcion.Value = inscripcion;
            pamInscripcion.DbType = DbType.String;
            await this.context.Database.ExecuteSqlRawAsync(sql, pamInscripcion);
        }

        public async Task<string> InsertEnfermoAsync(Enfermo enfermo)
        {
            using (DbCommand com = this.context.Database.GetDbConnection().CreateCommand())
            {
                string sql = "SP_INSERT_ENFERMO";
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = sql;

                DbParameter pamApellido = com.CreateParameter();
                pamApellido.ParameterName = "@apellido";
                pamApellido.Value = enfermo.Apellido;
                pamApellido.DbType = DbType.String;
                com.Parameters.Add(pamApellido);

                DbParameter pamDireccion = com.CreateParameter();
                pamDireccion.ParameterName = "@direccion";
                pamDireccion.Value = enfermo.Direccion;
                pamDireccion.DbType = DbType.String;
                com.Parameters.Add(pamDireccion);

                DbParameter pamFechaNac = com.CreateParameter();
                pamFechaNac.ParameterName = "@fecha_nac";
                pamFechaNac.Value = enfermo.FechaNacimiento;
                pamFechaNac.DbType = DbType.DateTime;
                com.Parameters.Add(pamFechaNac);

                DbParameter pamGenero = com.CreateParameter();
                pamGenero.ParameterName = "@genero";
                pamGenero.Value = enfermo.Genero;
                pamGenero.DbType = DbType.String;
                com.Parameters.Add(pamGenero);

                DbParameter pamNss = com.CreateParameter();
                pamNss.ParameterName = "@nss";
                pamNss.Value = enfermo.Nss;
                pamNss.DbType = DbType.String;
                com.Parameters.Add(pamNss);

                await com.Connection.OpenAsync();
                DbDataReader reader = await com.ExecuteReaderAsync();

                string inscripcionGenerada = null;
                if (reader.Read())
                {
                    inscripcionGenerada = reader["INSCRIPCION"].ToString();
                }

                await reader.CloseAsync();
                await com.Connection.CloseAsync();

                return inscripcionGenerada;
            }
        }
    }
}