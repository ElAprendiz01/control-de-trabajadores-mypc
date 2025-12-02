using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using CAPA_ENTIDAD;

namespace CAPA_DATO
{
    public class CD_CATALOGO
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_CATALOGO(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }
        #region INSERTAR_CATALOGO
        public void INSERTAR_CATALOGO(CE_CATALOGO obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = obj.Id_Tipo_Catalogo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = obj.Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = obj.Activo ?? (object)DBNull.Value;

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
                    mensaje = "Error al insertar el catálogo: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_CATALOGO
        public void ACTUALIZAR_CATALOGO(CE_CATALOGO obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Catalogo", SqlDbType.Int).Value = obj.Id_Catalogo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = obj.Id_Tipo_Catalogo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = obj.Nombre ?? (object)DBNull.Value;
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
                    mensaje = "Error al actualizar el catálogo: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion


        #region LISTAR_CATALOGO
        public List<CE_CATALOGO> LISTAR_CATALOGO(out int resultado, out string mensaje)
        {
            var lista_catalogo = new List<CE_CATALOGO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros necesarios para acción 3
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;
                cmd.Parameters.Add("@Id_Catalogo", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = DBNull.Value;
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
                            lista_catalogo.Add(new CE_CATALOGO
                            {
                                Id_Catalogo = dr["Id_Catalogo"] is DBNull ? null : Convert.ToInt32(dr["Id_Catalogo"]),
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
                    mensaje = "Error al listar catálogos: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return lista_catalogo;
            }
        }
        #endregion

        #region FILTRAR_CATALOGO
        public List<CE_CATALOGO> FILTRAR_CATALOGO(CE_CATALOGO obj, out int resultado, out string mensaje)
        {
            var lista_catalogo = new List<CE_CATALOGO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Acción 4: Filtro por nombre
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = obj.Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Catalogo", SqlDbType.Int).Value = DBNull.Value;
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
                            lista_catalogo.Add(new CE_CATALOGO
                            {
                                Id_Catalogo = dr["Id_Catalogo"] is DBNull ? null : Convert.ToInt32(dr["Id_Catalogo"]),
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
                    mensaje = "Error al filtrar catálogo: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return lista_catalogo;
            }
        }
        #endregion

        #region FILTRO_CATALOGO_POR_ID
        public List<CE_CATALOGO> BUSCAR_CATALOGO_POR_ID(CE_CATALOGO obj, out int resultado, out string mensaje)
        {
            var resultado_lista = new List<CE_CATALOGO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_CLS_CATALOGO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros necesarios para acción 5
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Catalogo", SqlDbType.Int).Value = obj.Id_Catalogo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Tipo_Catalogo", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = DBNull.Value;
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
                            resultado_lista.Add(new CE_CATALOGO
                            {
                                Id_Catalogo = dr["Id_Catalogo"] is DBNull ? null : Convert.ToInt32(dr["Id_Catalogo"]),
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
                    mensaje = "Error al buscar catálogo por ID: " + ex.Message;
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