using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Extensions.Configuration;
using CAPA_NEGOCIO;
using Microsoft.Data.SqlClient;

namespace CAPA_DATO
{
    public class CD_TIPO_CATALOGO
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_TIPO_CATALOGO(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region INSERTAR_TIPO_CATALOGO
        public void INSERTAR_TIPO_CATALOGO(CE_TIPO_CATALOGO obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_TIPO_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = obj.Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = obj.Activo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value; // Mismo valor en inserción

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
                    mensaje = "Error al insertar tipo de catálogo: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_TIPO_CATALOGO
        public void ACTUALIZAR_TIPO_CATALOGO(CE_TIPO_CATALOGO obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_TIPO_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = obj.Id_Tipo_Catalogo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = obj.Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = obj.Activo ?? (object)DBNull.Value;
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
                    mensaje = "Error al actualizar tipo de catálogo: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion


        #region LISTAR_TIPO_CATALOGO
        public List<CE_TIPO_CATALOGO> LISTAR_TIPO_CATALOGO(out int resultado, out string mensaje)
        {
            var listar_tipo_catalogo = new List<CE_TIPO_CATALOGO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_TIPO_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros requeridos por el SP
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = DBNull.Value;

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
                            listar_tipo_catalogo.Add(new CE_TIPO_CATALOGO
                            {
                                Id_Tipo_Catalogo = dr["Id_Tipo_Catalogo"] is DBNull ? null : Convert.ToInt32(dr["Id_Tipo_Catalogo"]),
                                Nombre = dr["Nombre"] is DBNull ? null : dr["Nombre"].ToString(),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                Activo = dr["Activo"] is DBNull ? (bool?)null : Convert.ToBoolean(dr["Activo"])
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
                    mensaje = "Error al listar tipos de catálogo: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return listar_tipo_catalogo;
            }
        }
        #endregion

        #region FILTRAR_TIPO_CATALOGO
        public List<CE_TIPO_CATALOGO> FILTRAR_TIPO_CATALOGO(CE_TIPO_CATALOGO obj, out int resultado, out string mensaje)
        {
            var listar_tipo_catalogo = new List<CE_TIPO_CATALOGO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_TIPO_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = obj.Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = DBNull.Value;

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
                            listar_tipo_catalogo.Add(new CE_TIPO_CATALOGO
                            {
                                Id_Tipo_Catalogo = dr["Id_Tipo_Catalogo"] is DBNull ? null : Convert.ToInt32(dr["Id_Tipo_Catalogo"]),
                                Nombre = dr["Nombre"] is DBNull ? null : dr["Nombre"].ToString(),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                Activo = dr["Activo"] is DBNull ? (bool?)null : Convert.ToBoolean(dr["Activo"])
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
                    mensaje = "Error al filtrar tipos de catálogo: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return listar_tipo_catalogo;
            }
        }
        #endregion

        #region BUSCAR_TIPO_CATALOGO_POR_ID
        public List<CE_TIPO_CATALOGO> BUSCAR_TIPO_CATALOGO_POR_ID(CE_TIPO_CATALOGO obj, out int resultado, out string mensaje)
        {
            var resultado_lista = new List<CE_TIPO_CATALOGO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_TIPO_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = obj.Id_Tipo_Catalogo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = DBNull.Value;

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
                            resultado_lista.Add(new CE_TIPO_CATALOGO
                            {
                                Id_Tipo_Catalogo = dr["Id_Tipo_Catalogo"] is DBNull ? null : Convert.ToInt32(dr["Id_Tipo_Catalogo"]),
                                Nombre = dr["Nombre"] is DBNull ? null : dr["Nombre"].ToString(),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                Activo = dr["Activo"] is DBNull ? (bool?)null : Convert.ToBoolean(dr["Activo"])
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
                    mensaje = "Error al buscar tipo de catálogo por ID: " + ex.Message;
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