using System;
using CAPA_ENTIDAD;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_DATO
{
    public class CD_ENTREGA_ACTIVOS
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_ENTREGA_ACTIVOS(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region INSERTAR_ENTREGA
        public void INSERTAR_ENTREGA(CE_ENTREGA_ACTIVO obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros de entrada
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 250)
                    .Value = obj.Observaciones ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Entrega", SqlDbType.Date)
                    .Value = obj.Fecha_Entrega ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int)
                    .Value = obj.Id_Creador ?? (object)DBNull.Value;
                // Para inserción, usamos el mismo Id de creador en modificador
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int)
                    .Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int)
                    .Value = obj.Id_Estado ?? (object)DBNull.Value;

                // Parámetros de salida
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int)
                   .Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255)
                   .Direction = ParameterDirection.Output;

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
                    mensaje = "Error al insertar entrega: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_ENTREGA
        public void ACTUALIZAR_ENTREGA(CE_ENTREGA_ACTIVO obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros de entrada
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int)
                   .Value = obj.Id_Entrega ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 250)
                   .Value = obj.Observaciones ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Entrega", SqlDbType.Date)
                   .Value = DBNull.Value; // no se actualiza
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int)
                   .Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int)
                   .Value = obj.Id_Modificador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int)
                   .Value = obj.Id_Estado ?? (object)DBNull.Value;

                // Parámetros de salida
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int)
                   .Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255)
                   .Direction = ParameterDirection.Output;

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
                    mensaje = "Error al actualizar entrega: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_ENTREGAS
        public List<CE_ENTREGA_ACTIVO> LISTAR_ENTREGAS(out int resultado, out string mensaje)
        {
            var lista = new List<CE_ENTREGA_ACTIVO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        foreach (DataRow dr in dt.Rows)
                        {
                            lista.Add(new CE_ENTREGA_ACTIVO
                            {
                                Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                Observaciones = dr["Observaciones"] is DBNull ? null : dr["Observaciones"].ToString(),
                                Fecha_Entrega = dr["Fecha_Entrega"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Entrega"]),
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
                    mensaje = "Error al listar entregas: " + ex.Message;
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

        #region FILTRAR_ENTREGAS_POR_FECHA
        public List<CE_ENTREGA_ACTIVO> FILTRAR_ENTREGAS(CE_ENTREGA_ACTIVO obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_ENTREGA_ACTIVO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Fecha_Entrega", SqlDbType.Date).Value = obj.Fecha_Entrega ?? (object)DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        foreach (DataRow dr in dt.Rows)
                        {
                            lista.Add(new CE_ENTREGA_ACTIVO
                            {
                                Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                Observaciones = dr["Observaciones"] is DBNull ? null : dr["Observaciones"].ToString(),
                                Fecha_Entrega = dr["Fecha_Entrega"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Entrega"]),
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
                    mensaje = "Error al filtrar entregas: " + ex.Message;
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

        #region BUSCAR_ENTREGA_POR_ID
        public List<CE_ENTREGA_ACTIVO> BUSCAR_ENTREGA_POR_ID(CE_ENTREGA_ACTIVO obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_ENTREGA_ACTIVO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = obj.Id_Entrega ?? (object)DBNull.Value;
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        foreach (DataRow dr in dt.Rows)
                        {
                            lista.Add(new CE_ENTREGA_ACTIVO
                            {
                                Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                Observaciones = dr["Observaciones"] is DBNull ? null : dr["Observaciones"].ToString(),
                                Fecha_Entrega = dr["Fecha_Entrega"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Entrega"]),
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
                    mensaje = "Error al buscar entrega por ID: " + ex.Message;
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


    }
}
