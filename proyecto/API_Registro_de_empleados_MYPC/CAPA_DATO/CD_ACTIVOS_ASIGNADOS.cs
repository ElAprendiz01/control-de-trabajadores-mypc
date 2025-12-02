using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using CAPA_ENTIDAD;
using System.Collections;

namespace CAPA_DATO
{
    public class CD_ACTIVOS_ASIGNADOS
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_ACTIVOS_ASIGNADOS(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region INSERTAR_ACTIVO_ASIGNADO
        public void INSERTAR_ACTIVO_ASIGNADO(CE_ACTIVOS_ASIGNADOS OBJ, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";
            using (var cmd = new SqlCommand("SP_TBL_ACTIVOS_ASIGNADOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = OBJ.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = OBJ.Tipo_Activo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_Activo", SqlDbType.Int).Value = OBJ.Tipo_Activo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Codigo_Interno", SqlDbType.NVarChar, 50).Value = OBJ.Codigo_Interno ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Devolucion", SqlDbType.Date).Value = OBJ.Fecha_Devolucion ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = OBJ.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = OBJ.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = OBJ.Id_Estado ?? (object)DBNull.Value;
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@O_Numero"].Value);
                    mensaje = cmd.Parameters["@O_Msg"].Value.ToString();
                    if (resultado != 0)
                        throw new Exception($"Error desde SP: {mensaje}");
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al insertar activo asignado: {ex.Message}");
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_ACTIVO_ASIGNADO
        public void ACTUALIZAR_ACTIVO_ASIGNADO(CE_ACTIVOS_ASIGNADOS OBJ, out int resultado, out string mensaje)
        {
            using (var cmd = new SqlCommand("SP_TBL_ACTIVOS_ASIGNADOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_ActivoAsignado", SqlDbType.Int).Value = OBJ.Id_ActivoAsignado ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = OBJ.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Tipo_Activo", SqlDbType.Int).Value = OBJ.Tipo_Activo ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Codigo_Interno", SqlDbType.NVarChar, 50).Value = OBJ.Codigo_Interno ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Fecha_Devolucion", SqlDbType.Date).Value = OBJ.Fecha_Devolucion ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = OBJ.Id_Modificador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = OBJ.Id_Estado ?? (object)DBNull.Value;
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@O_Numero"].Value);
                    mensaje = Convert.ToString(cmd.Parameters["@O_Msg"].Value);

                    if (resultado != 0)
                        throw new Exception($"Error desde SP: {mensaje}");
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al actualizar activo asignado: {ex.Message}");
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_ACTIVOS_ASIGNADOS
        public List<CE_ACTIVOS_ASIGNADOS> LISTAR_ACTIVOS_ASIGNADOS(out int resultado, out string mensaje)
        {
            var lista_activos = new List<CE_ACTIVOS_ASIGNADOS>();

            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ACTIVOS_ASIGNADOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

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
                                lista_activos.Add(new CE_ACTIVOS_ASIGNADOS
                                {
                                    Id_ActivoAsignado = dr["Id_ActivoAsignado"] is DBNull ? null : Convert.ToInt32(dr["Id_ActivoAsignado"]),
                                    Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                    Tipo_Activo = dr["Tipo_Activo"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Activo"]),
                                    Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                    Codigo_Interno = dr["Codigo_Interno"]?.ToString(),
                                    Fecha_Asignacion = dr["Fecha_Asignacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Asignacion"]),
                                    Fecha_Devolucion = dr["Fecha_Devolucion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Devolucion"]),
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
                        throw new Exception($"Error al listar activos asignados: {ex.Message}");
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista_activos;
        }
        #endregion

        #region FILTRAR_ACTIVOS_ASIGNADOS
        public List<CE_ACTIVOS_ASIGNADOS> FILTRAR_ACTIVOS_ASIGNADOS(CE_ACTIVOS_ASIGNADOS obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_ACTIVOS_ASIGNADOS>();

            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";
            using (var cmd = new SqlCommand("SP_TBL_ACTIVOS_ASIGNADOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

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
                                lista.Add(new CE_ACTIVOS_ASIGNADOS
                                {
                                    Id_ActivoAsignado = dr["Id_ActivoAsignado"] is DBNull ? null : Convert.ToInt32(dr["Id_ActivoAsignado"]),
                                    Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                    Tipo_Activo = dr["Tipo_Activo"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Activo"]),

                                    Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                    Codigo_Interno = dr["Codigo_Interno"]?.ToString(),
                                    Fecha_Asignacion = dr["Fecha_Asignacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Asignacion"]),
                                    Fecha_Devolucion = dr["Fecha_Devolucion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Devolucion"]),
                                    Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                    Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                    Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                    Id_Estado = dr["Id_Estado"] is DBNull ? null : Convert.ToInt32(dr["Id_Estado"])
                                });
                            }
                        }
                        resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value  ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value): -999;

                        mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error al filtrar activos asignados: {ex.Message}");
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista;
        }
        #endregion

        #region FILTRAR_POR_ID
        public List<CE_ACTIVOS_ASIGNADOS> ASIGNACION_DE_ACTIVOFILTRO_POR_ID(CE_ACTIVOS_ASIGNADOS obj, out int resultado, out string mensaje )
        {
            // creo la avriable para la lista
            var lista_activos_asignados = new List<CE_ACTIVOS_ASIGNADOS>();
            //mando imprimir mensaje si no hay mensaje desde el sp4
            resultado = -1;
            mensaje = "sin repuesta del procedimeinto";
            // con un using mando a llamar el procedimeinto alamncenao 
            using(var cmd = new SqlCommand("SP_TBL_ACTIVOS_ASIGNADOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                // indico que es in sp 
                cmd.CommandType = CommandType.StoredProcedure;

                //mando a llamar los parametros que requiere el sp 
                // Parámetros
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_ActivoAsignado", SqlDbType.Int).Value = obj.Id_ActivoAsignado ?? (object)DBNull.Value;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
                // creo el try 
                try
                {
                    // creo un using para guardar la tabla de esta manera 
                    using (var da = new SqlDataAdapter(cmd)) 
                    {
                        // creo la variable para la tabla 
                        var tabla = new DataTable();
                        //llamo en da por fill
                        da.Fill(tabla);
                        // creo un if donde la tabla es mayor a 0 entonces entra en el bucel
                        if (tabla.Rows.Count > 0)
                        { 
                            // entra el foreach
                            foreach (DataRow dr in tabla.Rows) // datarow es una funcion de C#
                            {
                                lista_activos_asignados.Add(new CE_ACTIVOS_ASIGNADOS
                                {
                                    Id_ActivoAsignado = dr["Id_ActivoAsignado"] is DBNull ? null : Convert.ToInt32(dr["Id_ActivoAsignado"]),
                                    Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                    Tipo_Activo = dr["Tipo_Activo"] is DBNull ? null : Convert.ToInt32(dr["Tipo_Activo"]),

                                    Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                    Codigo_Interno = dr["Codigo_Interno"]?.ToString(),
                                    Fecha_Asignacion = dr["Fecha_Asignacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Asignacion"]),
                                    Fecha_Devolucion = dr["Fecha_Devolucion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Devolucion"]),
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



                

                }
                catch (Exception ex )
                {

                    resultado = -1;
                    mensaje = "erro al buscar este id" + ex.Message;
                }
                // creamos un finaly para cerrar la conexion 
                finally
                {
                    // mando a cerrar la conexion 
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
                // mando a retornar la lista
                return lista_activos_asignados;

            }

              
        }
        #endregion
    }
}