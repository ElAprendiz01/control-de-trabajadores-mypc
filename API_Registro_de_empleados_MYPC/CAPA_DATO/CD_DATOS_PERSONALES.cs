using CAPA_ENTIDAD;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_DATO
{
    public class CD_DATOS_PERSONALES
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_DATOS_PERSONALES(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }


        #region INSERTAR_DATOS_PERSONALES
        public void INSERTAR_DATOS_PERSONALES(CE_DATOS_PERSONALES obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_DATOS_PERSONALES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Genero", SqlDbType.Int).Value = obj.Genero ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Primer_Nombre", SqlDbType.NVarChar, 50).Value = obj.Primer_Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Segundo_Nombre", SqlDbType.NVarChar, 50).Value = obj.Segundo_Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Primer_Apellido", SqlDbType.NVarChar, 50).Value = obj.Primer_Apellido ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Segundo_Apellido", SqlDbType.NVarChar, 50).Value = obj.Segundo_Apellido ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Nacimiento", SqlDbType.Date).Value = obj.Fecha_Nacimiento ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_DNI", SqlDbType.Int).Value = obj.Tipo_DNI ?? (object)DBNull.Value;
                cmd.Parameters.Add("@DNI", SqlDbType.VarChar, 20).Value = obj.DNI ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

                // Trazabilidad
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value; // ambos iguales al insertar

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al insertar datos personales: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_DATOS_PERSONALES
        public void ACTUALIZAR_DATOS_PERSONALES(CE_DATOS_PERSONALES obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_DATOS_PERSONALES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Genero", SqlDbType.Int).Value = obj.Genero ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Primer_Nombre", SqlDbType.NVarChar, 50).Value = obj.Primer_Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Segundo_Nombre", SqlDbType.NVarChar, 50).Value = obj.Segundo_Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Primer_Apellido", SqlDbType.NVarChar, 50).Value = obj.Primer_Apellido ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Segundo_Apellido", SqlDbType.NVarChar, 50).Value = obj.Segundo_Apellido ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Nacimiento", SqlDbType.Date).Value = obj.Fecha_Nacimiento ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_DNI", SqlDbType.Int).Value = obj.Tipo_DNI ?? (object)DBNull.Value;
                cmd.Parameters.Add("@DNI", SqlDbType.VarChar, 20).Value = obj.DNI ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

                // Solo modificador
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Modificador ?? (object)DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al actualizar datos personales: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_DATOS_PERSONALES
        public List<CE_DATOS_PERSONALES> LISTAR_DATOS_PERSONALES(out int resultado, out string mensaje)
        {
            var lista = new List<CE_DATOS_PERSONALES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_DATOS_PERSONALES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Genero", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Primer_Nombre", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Segundo_Nombre", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Primer_Apellido", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Segundo_Apellido", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Fecha_Nacimiento", SqlDbType.Date).Value = DBNull.Value;
                cmd.Parameters.Add("@Tipo_DNI", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@DNI", SqlDbType.VarChar, 20).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var tabla = new DataTable();
                        da.Fill(tabla);

                        foreach (DataRow dr in tabla.Rows)
                        {
                            lista.Add(new CE_DATOS_PERSONALES
                            {
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Genero = dr["Genero"] is DBNull ? null : Convert.ToInt32(dr["Genero"]),
                                Primer_Nombre = dr["Primer_Nombre"] is DBNull ? null : dr["Primer_Nombre"].ToString(),
                                Segundo_Nombre = dr["Segundo_Nombre"] is DBNull ? null : dr["Segundo_Nombre"].ToString(),
                                Primer_Apellido = dr["Primer_Apellido"] is DBNull ? null : dr["Primer_Apellido"].ToString(),
                                Segundo_Apellido = dr["Segundo_Apellido"] is DBNull ? null : dr["Segundo_Apellido"].ToString(),
                                Fecha_Nacimiento = dr["Fecha_Nacimiento"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Nacimiento"]),
                                Tipo_DNI = dr["Tipo_DNI"] is DBNull ? null : Convert.ToInt32(dr["Tipo_DNI"]),
                                DNI = dr["DNI"] is DBNull ? null : dr["DNI"].ToString(),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                Id_Estado = dr["Id_Estado"] is DBNull ? null : Convert.ToInt32(dr["Id_Estado"])
                            });
                        }
                    }

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al listar datos personales: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return lista;
            }
        }
        #endregion


        #region FILTRAR_DATOS_PERSONALES
        public List<CE_DATOS_PERSONALES> FILTRAR_DATOS_PERSONALES(CE_DATOS_PERSONALES obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_DATOS_PERSONALES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_DATOS_PERSONALES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Primer_Nombre", SqlDbType.NVarChar, 50).Value = obj.Primer_Nombre ?? (object)DBNull.Value;

                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Genero", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Segundo_Nombre", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Primer_Apellido", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Segundo_Apellido", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Fecha_Nacimiento", SqlDbType.Date).Value = DBNull.Value;
                cmd.Parameters.Add("@Tipo_DNI", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@DNI", SqlDbType.VarChar, 20).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var tabla = new DataTable();
                        da.Fill(tabla);

                        foreach (DataRow dr in tabla.Rows)
                        {
                            lista.Add(new CE_DATOS_PERSONALES
                            {
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Genero = dr["Genero"] is DBNull ? null : Convert.ToInt32(dr["Genero"]),
                                Primer_Nombre = dr["Primer_Nombre"] is DBNull ? null : dr["Primer_Nombre"].ToString(),
                                Segundo_Nombre = dr["Segundo_Nombre"] is DBNull ? null : dr["Segundo_Nombre"].ToString(),
                                Primer_Apellido = dr["Primer_Apellido"] is DBNull ? null : dr["Primer_Apellido"].ToString(),
                                Segundo_Apellido = dr["Segundo_Apellido"] is DBNull ? null : dr["Segundo_Apellido"].ToString(),
                                Fecha_Nacimiento = dr["Fecha_Nacimiento"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Nacimiento"]),
                                Tipo_DNI = dr["Tipo_DNI"] is DBNull ? null : Convert.ToInt32(dr["Tipo_DNI"]),
                                DNI = dr["DNI"] is DBNull ? null : dr["DNI"].ToString(),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                Id_Estado = dr["Id_Estado"] is DBNull ? null : Convert.ToInt32(dr["Id_Estado"])
                            });
                        }
                    }

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al filtrar datos personales: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return lista;
            }
        }
        #endregion

        #region FILTRO_DATOS_PERSONALES_POR_ID
        public List<CE_DATOS_PERSONALES> BUSCAR_DATOS_PERSONALES_POR_ID(CE_DATOS_PERSONALES obj, out int resultado, out string mensaje)
        {
            var resultado_lista = new List<CE_DATOS_PERSONALES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_DATOS_PERSONALES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros requeridos para acción 5
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;

                cmd.Parameters.Add("@Genero", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Primer_Nombre", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Segundo_Nombre", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Primer_Apellido", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Segundo_Apellido", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Fecha_Nacimiento", SqlDbType.Date).Value = DBNull.Value;
                cmd.Parameters.Add("@Tipo_DNI", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@DNI", SqlDbType.VarChar, 20).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var tabla = new DataTable();
                        da.Fill(tabla);

                        foreach (DataRow dr in tabla.Rows)
                        {
                            resultado_lista.Add(new CE_DATOS_PERSONALES
                            {
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Genero = dr["Genero"] is DBNull ? null : Convert.ToInt32(dr["Genero"]),
                                Primer_Nombre = dr["Primer_Nombre"] is DBNull ? null : dr["Primer_Nombre"].ToString(),
                                Segundo_Nombre = dr["Segundo_Nombre"] is DBNull ? null : dr["Segundo_Nombre"].ToString(),
                                Primer_Apellido = dr["Primer_Apellido"] is DBNull ? null : dr["Primer_Apellido"].ToString(),
                                Segundo_Apellido = dr["Segundo_Apellido"] is DBNull ? null : dr["Segundo_Apellido"].ToString(),
                                Fecha_Nacimiento = dr["Fecha_Nacimiento"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Nacimiento"]),
                                Tipo_DNI = dr["Tipo_DNI"] is DBNull ? null : Convert.ToInt32(dr["Tipo_DNI"]),
                                DNI = dr["DNI"] is DBNull ? null : dr["DNI"].ToString(),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                Id_Estado = dr["Id_Estado"] is DBNull ? null : Convert.ToInt32(dr["Id_Estado"])
                            });
                        }
                    }

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al buscar datos personales por ID: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return resultado_lista;
            }
        }
        #endregion
    }
}
