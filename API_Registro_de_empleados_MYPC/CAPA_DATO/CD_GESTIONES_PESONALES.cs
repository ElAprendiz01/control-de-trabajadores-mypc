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
    public class CD_GESTIONES_PESONALES
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_GESTIONES_PESONALES(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }
        #region INSERTAR_GESTION_PERSONAL
        public void INSERTAR_GESTION_PERSONAL(CE_GESTIONES_PERSONALES obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_GESTION_PERSONAL_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Ingreso", SqlDbType.Date).Value = obj.Fecha_Ingreso ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Dias_Vacaciones", SqlDbType.Decimal).Value = obj.Dias_Vacaciones ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Permisos", SqlDbType.NVarChar, 200).Value = obj.Permisos ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();
                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value) : -999;
                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al insertar gestión personal: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_GESTION_PERSONAL
        public void ACTUALIZAR_GESTION_PERSONAL(CE_GESTIONES_PERSONALES obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_GESTION_PERSONAL_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Gestion", SqlDbType.Int).Value = obj.Id_Gestion ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Ingreso", SqlDbType.Date).Value = obj.Fecha_Ingreso ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Dias_Vacaciones", SqlDbType.Decimal).Value = obj.Dias_Vacaciones ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Permisos", SqlDbType.NVarChar, 200).Value = obj.Permisos ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Modificador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();
                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value) : -999;
                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al actualizar gestión personal: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_GESTION_PERSONAL
        public List<CE_GESTIONES_PERSONALES> LISTAR_GESTION_PERSONAL(out int resultado, out string mensaje)
        {
            var lista = new List<CE_GESTIONES_PERSONALES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_GESTION_PERSONAL_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;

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
                            lista.Add(new CE_GESTIONES_PERSONALES
                            {
                                Id_Gestion = dr["Id_Gestion"] is DBNull ? null : Convert.ToInt32(dr["Id_Gestion"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Fecha_Ingreso = dr["Fecha_Ingreso"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Ingreso"]),
                                Dias_Vacaciones = dr["Dias_Vacaciones"] is DBNull ? null : Convert.ToDecimal(dr["Dias_Vacaciones"]),
                                Permisos = dr["Permisos"]?.ToString(),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                Id_Estado = dr["Id_Estado"] is DBNull ? null : Convert.ToInt32(dr["Id_Estado"])
                            });
                        }
                    }

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value) : -999;
                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al listar gestiones personales: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista;
        }
        #endregion

        #region FILTRAR_GESTION_PERSONAL
        public List<CE_GESTIONES_PERSONALES> FILTRAR_GESTION_PERSONAL(CE_GESTIONES_PERSONALES obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_GESTIONES_PERSONALES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_GESTION_PERSONAL_4_9_EXT", _CONEXION.abrirconexion()))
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
                            lista.Add(new CE_GESTIONES_PERSONALES
                            {
                                Id_Gestion = dr["Id_Gestion"] is DBNull ? null : Convert.ToInt32(dr["Id_Gestion"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Fecha_Ingreso = dr["Fecha_Ingreso"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Ingreso"]),
                                Dias_Vacaciones = dr["Dias_Vacaciones"] is DBNull ? null : Convert.ToDecimal(dr["Dias_Vacaciones"]),
                                Permisos = dr["Permisos"]?.ToString(),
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
                    mensaje = "Error al filtrar gestiones personales: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista;
        }
        #endregion

        #region BUSCAR_GESTION_PERSONAL_POR_ID
        public List<CE_GESTIONES_PERSONALES> BUSCAR_GESTION_PERSONAL_POR_ID(CE_GESTIONES_PERSONALES OBJ, out int resultado, out string mensaje)
        {
            var lista = new List<CE_GESTIONES_PERSONALES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_GESTION_PERSONAL_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Gestion", SqlDbType.Int).Value = OBJ.Id_Gestion ?? (object)DBNull.Value;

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
                            lista.Add(new CE_GESTIONES_PERSONALES
                            {
                                Id_Gestion = dr["Id_Gestion"] is DBNull ? null : Convert.ToInt32(dr["Id_Gestion"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Fecha_Ingreso = dr["Fecha_Ingreso"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Ingreso"]),
                                Dias_Vacaciones = dr["Dias_Vacaciones"] is DBNull ? null : Convert.ToDecimal(dr["Dias_Vacaciones"]),
                                Permisos = dr["Permisos"]?.ToString(),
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
                    mensaje = "Error al consultar gestión por ID: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista;
        }
        #endregion


    }
}
