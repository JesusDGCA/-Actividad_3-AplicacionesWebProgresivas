using System.Data.SqlClient;
using System.Data;
using prjAPI4.Models.catEmpleados;

namespace prjAPI4.Data
{
    public class clsCatEmpleadosData
    {
        private readonly string? conexion;

        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL");
        }

        public async Task<List<clsCatEmpleados>> listaEmpleados()
        {
            List<clsCatEmpleados> lista = new List<clsCatEmpleados>();

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listaEmpleados", con);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new clsCatEmpleados()
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                            strNombreCompleto = reader["NombreCompleto"]?.ToString(),
                            strCorreo = reader["Correo"]?.ToString(),
                            dblSueldo = Convert.ToDouble(reader["Sueldo"]),
                            strFechaContratacion = reader["FechaContratacion"].ToString(),
                            strEstatus = reader["Estatus"]?.ToString()
                        });
                    }
                }

            }
            return lista;
        }

        public async Task<clsCatEmpleados> ObtenerEmpleado(int pinIdEmpleado)
        {
            clsCatEmpleados objeEmpleado = new clsCatEmpleados();

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_obtenerEmpleado", con);

                cmd.Parameters.AddWithValue("@IdEmpleado", pinIdEmpleado);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        objeEmpleado = new clsCatEmpleados()
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                            strNombreCompleto = reader["NombreCompleto"]?.ToString(),
                            strCorreo = reader["Correo"]?.ToString(),
                            dblSueldo = Convert.ToDouble(reader["Sueldo"]),
                            strFechaContratacion = reader["FechaContratacion"].ToString(),
                            strEstatus = reader["Estatus"]?.ToString()
                        };
                    }
                }
            }
            return objeEmpleado;
        }


        public async Task<bool> CrearEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            bool bolrespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_crearEmpleado", con);

                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleado.dblSueldo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaContratacion", pobjCatEmpleado.strFechaContratacion ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus ?? (object)DBNull.Value);

                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await con.OpenAsync();

                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    bolrespuesta = rowsAffected > 0;
                }
                catch (Exception)
                {
                    bolrespuesta = false;
                }
            }
            return bolrespuesta;
        }


        public async Task<bool> EditarEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            bool bolrespuesta = true;
            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_editarEmpleado", con);
                cmd.Parameters.AddWithValue("@IdEmpleado", pobjCatEmpleado.intIdEmpleado);
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleado.dblSueldo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaContratacion", pobjCatEmpleado.strFechaContratacion ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus ?? (object)DBNull.Value);
                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    bolrespuesta = rowsAffected > 0;
                }
                catch (Exception)
                {
                    bolrespuesta = false;
                }
            }
            return bolrespuesta;
        }

        public async Task<bool> EliminarEmpleado(int pinIdEmpleado)
        {
            bool bolrespuesta = true;
            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminarEmpleado", con);
                cmd.Parameters.AddWithValue("@IdEmpleado", pinIdEmpleado);
                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    bolrespuesta = rowsAffected > 0;
                }
                catch (Exception)
                {
                    bolrespuesta = false;
                }
            }
            return bolrespuesta;
        }

        internal async Task<bool> Crear(clsCatEmpleados objeEmpleado)
        {
            throw new NotImplementedException();
        }
    }
}