using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using CAPA_ENTIDAD;

namespace CAPA_DATO
{
    public class CD_Contacto
    {
        private readonly CD_CONEXION _CONEXION; 
        DataTable Tabla = new DataTable(); 
        SqlCommand cmd = new SqlCommand(); 
        SqlDataAdapter da = new SqlDataAdapter(); 
        public CD_Contacto(IConfiguration configuration) 
        {
            _CONEXION = new CD_CONEXION(configuration); 
        }

        #region INSERTAR_CONTACTO
        public void INSERTAR_CONTACTO(CE_Contacto obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_CONTACTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_Contacto", SqlDbType.Int).Value = obj.Tipo_Contacto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Contacto", SqlDbType.NVarChar, 100).Value = obj.Contacto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value; // Igual en inserción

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
                    mensaje = "Error al insertar contacto: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_CONTACTO
        public void ACTUALIZAR_CONTACTO(CE_Contacto obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_CONTACTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Contacto", SqlDbType.Int).Value = obj.Id_Contacto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_Contacto", SqlDbType.Int).Value = obj.Tipo_Contacto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Contacto", SqlDbType.NVarChar, 100).Value = obj.Contacto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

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
                    mensaje = "Error al actualizar contacto: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_CONTACTO
        public List<CE_Contacto> LISTAR_CONTACTO(out int resultado, out string mensaje)
        {
            var lista_contactos = new List<CE_Contacto>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_CONTACTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;

                // Parámetros de salida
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
                            lista_contactos.Add(new CE_Contacto
                            {
                                Id_Contacto = dr["Id_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Id_Contacto"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Tipo_Contacto = dr["Tipo_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Contacto"]),
                                Contacto = dr["Contacto"]?.ToString(),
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
                    mensaje = "Error al listar contactos: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista_contactos;
        }
        #endregion

        #region FILTRAR_CONTACTO
        public List<CE_Contacto> FILTRAR_CONTACTO(CE_Contacto obj, out int resultado, out string mensaje)
        {
            var lista_contacto = new List<CE_Contacto>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_CONTACTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;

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
                            lista_contacto.Add(new CE_Contacto
                            {
                                Id_Contacto = dr["Id_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Id_Contacto"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Tipo_Contacto = dr["Tipo_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Contacto"]),
                                Contacto = dr["Contacto"]?.ToString(),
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
                    mensaje = "Error al filtrar contacto: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista_contacto;
        }
        #endregion

        #region BUSCAR_CONTACTO_POR_ID
        public List<CE_Contacto> BUSCAR_CONTACTO_POR_ID(CE_Contacto obj, out int resultado, out string mensaje)
        {
            var resultado_lista = new List<CE_Contacto>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_CONTACTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros requeridos por el SP
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Contacto", SqlDbType.Int).Value = obj.Id_Contacto ?? (object)DBNull.Value;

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
                            resultado_lista.Add(new CE_Contacto
                            {
                                Id_Contacto = dr["Id_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Id_Contacto"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Tipo_Contacto = dr["Tipo_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Contacto"]),
                                Contacto = dr["Contacto"]?.ToString(),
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
                    mensaje = "Error al buscar contacto por ID: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return resultado_lista;
        }
        #endregion
    }
}
