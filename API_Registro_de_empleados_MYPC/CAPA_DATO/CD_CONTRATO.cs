using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using CAPA_ENTIDAD;

namespace CAPA_DATO
{
    public class CD_CONTRATO
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_CONTRATO(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region INSERTAR_CONTRATO
        public void INSERTAR_CONTRATO(CE_CONTRATO OBJ, out int resultado, out string mensaje)
        {
            using (var cmd = new SqlCommand("SP_TBL_CONTRATO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = OBJ.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Puesto", SqlDbType.Int).Value = OBJ.Id_Puesto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_Contrato", SqlDbType.Int).Value = OBJ.Tipo_Contrato ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Inicio", SqlDbType.Date).Value = OBJ.Fecha_Inicio ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Fin", SqlDbType.Date).Value = OBJ.Fecha_Fin ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = OBJ.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = OBJ.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = OBJ.Id_Estado ?? (object)DBNull.Value;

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
                    mensaje = "Error al insertar el estado: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_CONTRATO
        public void ACTUALIZAR_CONTRATO(CE_CONTRATO OBJ, out int resultado, out string mensaje )
        {
            using (var cmd = new SqlCommand("SP_TBL_CONTRATO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Contrato", SqlDbType.Int).Value = OBJ.Id_Contrato ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = OBJ.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Puesto", SqlDbType.Int).Value = OBJ.Id_Puesto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_Contrato", SqlDbType.Int).Value = OBJ.Tipo_Contrato ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Inicio", SqlDbType.Date).Value = OBJ.Fecha_Inicio ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Fin", SqlDbType.Date).Value = OBJ.Fecha_Fin ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = OBJ.Id_Modificador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = OBJ.Id_Estado ?? (object)DBNull.Value;
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.VarChar, 255).Direction = ParameterDirection.Output;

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
                    mensaje = "Error al insertar el estado: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_CONTRATO
        public List<CE_CONTRATO> LISTAR_CONTRATO(out int resultado, out string mensaje)
        {
            var lista_contratos = new List<CE_CONTRATO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";
            using (var cmd = new SqlCommand("SP_TBL_CONTRATO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;

                cmd.Parameters.Add("@Id_Contrato", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.VarChar, 255).Direction = ParameterDirection.Output;

                using (var da = new SqlDataAdapter(cmd))
                {
                    var tabla = new DataTable();
                    try
                    {
                        da.Fill(tabla);
                        if (tabla.Rows.Count > 0)
                        {
                            foreach (DataRow dr in tabla.Rows)
                            {
                                lista_contratos.Add(new CE_CONTRATO
                                {
                                    Id_Contrato = dr["Id_Contrato"] is DBNull ? null : Convert.ToInt32(dr["Id_Contrato"]),
                                    Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                    Id_Puesto = dr["Id_Puesto"] is DBNull ? null : Convert.ToInt32(dr["Id_Puesto"]),
                                    Tipo_Contrato = dr["Tipo_Contrato"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Contrato"]),
                                    Fecha_Inicio = dr["Fecha_Inicio"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Inicio"]),
                                    Fecha_Fin = dr["Fecha_Fin"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Fin"]),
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
                        mensaje = "Error al listar contratos: " + ex.Message;
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista_contratos;
        }
        #endregion

        #region FILTRAR_CONTRATO
        public List<CE_CONTRATO> FILTRAR_CONTRATO(CE_CONTRATO obj, out int resultado, out string mensaje)
        { // verificar con el SP
            var lista_contratos = new List<CE_CONTRATO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";
            using (var cmd = new SqlCommand("SP_TBL_CONTRATO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Id_Contrato", SqlDbType.Int).Value = obj.Id_Contrato ?? (object)DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.VarChar, 255).Direction = ParameterDirection.Output;

                using (var da = new SqlDataAdapter(cmd))
                {
                    var tabla = new DataTable();
                    try
                    {
                        da.Fill(tabla);
                        if (tabla.Rows.Count > 0)
                        {
                            foreach (DataRow dr in tabla.Rows)
                            {
                                lista_contratos.Add(new CE_CONTRATO
                                {
                                    Id_Contrato = dr["Id_Contrato"] is DBNull ? null : Convert.ToInt32(dr["Id_Contrato"]),
                                    Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                    Id_Puesto = dr["Id_Puesto"] is DBNull ? null : Convert.ToInt32(dr["Id_Puesto"]),
                                    Tipo_Contrato = dr["Tipo_Contrato"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Contrato"]),
                                    Fecha_Inicio = dr["Fecha_Inicio"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Inicio"]),
                                    Fecha_Fin = dr["Fecha_Fin"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Fin"]),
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
                        mensaje = "Error al filtrar contratos: " + ex.Message;
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista_contratos;
        }
        #endregion

        #region BUSCAR_CONTRATO_POR_ID_PERSONA
        public List<CE_CONTRATO> BUSCAR_CONTRATO_POR_ID_PERSONA(CE_CONTRATO obj, out int resultado, out string mensaje)
        {
            var lista_contratos = new List<CE_CONTRATO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_CONTRATO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros de entrada
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;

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
                            lista_contratos.Add(new CE_CONTRATO
                            {
                                Id_Contrato = dr["Id_Contrato"] is DBNull ? null : Convert.ToInt32(dr["Id_Contrato"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Id_Puesto = dr["Id_Puesto"] is DBNull ? null : Convert.ToInt32(dr["Id_Puesto"]),
                                Tipo_Contrato = dr["Tipo_Contrato"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Contrato"]),
                                Fecha_Inicio = dr["Fecha_Inicio"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Inicio"]),
                                Fecha_Fin = dr["Fecha_Fin"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Fin"]),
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
                    mensaje = "Error al buscar contrato por ID_PERSONA: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista_contratos;
        }
        #endregion
    }
}