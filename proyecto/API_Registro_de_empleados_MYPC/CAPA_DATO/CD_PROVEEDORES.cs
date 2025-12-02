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
    public class CD_PROVEEDORES
    {
        private readonly CD_CONEXION _CONEXION; // instancia de la clase CD_CONEXION para manejar la conexión a la base de datos
        DataTable dt = new DataTable(); // objeto DataTable para almacenar los resultados de las consultas
        SqlCommand cmd = new SqlCommand(); // objeto SqlCommand para ejecutar comandos SQL
        SqlDataAdapter da = new SqlDataAdapter(); // objeto SqlDataAdapter para llenar el DataTable con los resultados de la consulta
        public CD_PROVEEDORES(IConfiguration configuration) // constructor que recibe la configuración de la aplicación
        {
            _CONEXION = new CD_CONEXION(configuration); // inicializa la conexión a la base de datos
        }

        #region INSERTAR_PROVEEDOR
        public void INSERTAR_PROVEEDOR(CE_PROVEEDORES obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PROVEEDORES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Contacto", SqlDbType.Int).Value = obj.Id_Contacto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Direccion", SqlDbType.Int).Value = obj.Id_Direccion ?? (object)DBNull.Value;
                cmd.Parameters.Add("@RUC", SqlDbType.NVarChar, 20).Value = obj.RUC ?? (object)DBNull.Value;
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
                    mensaje = "Error al insertar proveedor: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_PROVEEDOR
        public void ACTUALIZAR_PROVEEDOR(CE_PROVEEDORES obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PROVEEDORES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Proveedor", SqlDbType.Int).Value = obj.Id_Proveedor ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Contacto", SqlDbType.Int).Value = obj.Id_Contacto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Direccion", SqlDbType.Int).Value = obj.Id_Direccion ?? (object)DBNull.Value;
                cmd.Parameters.Add("@RUC", SqlDbType.NVarChar, 20).Value = obj.RUC ?? (object)DBNull.Value;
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
                    mensaje = "Error al actualizar proveedor: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_PROVEEDORES
        public List<CE_PROVEEDORES> LISTAR_PROVEEDORES(out int resultado, out string mensaje)
        {
            var lista = new List<CE_PROVEEDORES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PROVEEDORES_4_9_EXT", _CONEXION.abrirconexion()))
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
                            lista.Add(new CE_PROVEEDORES
                            {
                                Id_Proveedor = dr["Id_Proveedor"] is DBNull ? null : Convert.ToInt32(dr["Id_Proveedor"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Id_Contacto = dr["Id_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Id_Contacto"]),
                                Id_Direccion = dr["Id_Direccion"] is DBNull ? null : Convert.ToInt32(dr["Id_Direccion"]),
                                RUC = dr["RUC"]?.ToString(),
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
                    mensaje = "Error al listar proveedores: " + ex.Message;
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


        #region FILTRAR_PROVEEDOR_POR_RUC
        public List<CE_PROVEEDORES> FILTRAR_PROVEEDOR_POR_RUC(CE_PROVEEDORES obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_PROVEEDORES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PROVEEDORES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@RUC", SqlDbType.NVarChar, 20).Value = obj.RUC ?? (object)DBNull.Value;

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
                            lista.Add(new CE_PROVEEDORES
                            {
                                Id_Proveedor = dr["Id_Proveedor"] is DBNull ? null : Convert.ToInt32(dr["Id_Proveedor"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Id_Contacto = dr["Id_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Id_Contacto"]),
                                Id_Direccion = dr["Id_Direccion"] is DBNull ? null : Convert.ToInt32(dr["Id_Direccion"]),
                                RUC = dr["RUC"]?.ToString(),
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
                    mensaje = "Error al filtrar proveedores por RUC: " + ex.Message;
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

        #region BUSCAR_PROVEEDOR_POR_ID
        public List<CE_PROVEEDORES> BUSCAR_PROVEEDOR_POR_ID(CE_PROVEEDORES obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_PROVEEDORES>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PROVEEDORES_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Proveedor", SqlDbType.Int).Value = obj.Id_Proveedor ?? (object)DBNull.Value;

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
                            lista.Add(new CE_PROVEEDORES
                            {
                                Id_Proveedor = dr["Id_Proveedor"] is DBNull ? null : Convert.ToInt32(dr["Id_Proveedor"]),
                                Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                Id_Contacto = dr["Id_Contacto"] is DBNull ? null : Convert.ToInt32(dr["Id_Contacto"]),
                                Id_Direccion = dr["Id_Direccion"] is DBNull ? null : Convert.ToInt32(dr["Id_Direccion"]),
                                RUC = dr["RUC"]?.ToString(),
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
                    mensaje = "Error al consultar proveedor por ID: " + ex.Message;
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
