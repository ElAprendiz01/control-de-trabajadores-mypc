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
    public class CD_PRODUCTO
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_PRODUCTO(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region INSERTAR_PRODUCTO
        public void INSERTAR_PRODUCTO(CE_PRODUCTO obj, int cantidadInicial, DateTime fecha_vence, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PRODUCTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Proveedor", SqlDbType.Int).Value = obj.Id_Proveedor ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Detalle", SqlDbType.NVarChar, 255).Value = obj.Detalle ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Codigo_Producto", SqlDbType.NVarChar, 50).Value = obj.Codigo_Producto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Marca", SqlDbType.Int).Value = obj.Id_Marca ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Tipo_Producto", SqlDbType.Int).Value = obj.Id_Tipo_Producto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@fecha_vence", SqlDbType.Date).Value = fecha_vence;
                cmd.Parameters.Add("@Cantidad_Inicial", SqlDbType.Int).Value = cantidadInicial;
                cmd.Parameters.Add("@Fecha_Ingreso", SqlDbType.Date).Value = obj.Fecha_Ingreso ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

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
                    mensaje = "Error al insertar producto: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_PRODUCTO
        public void ACTUALIZAR_PRODUCTO(CE_PRODUCTO obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PRODUCTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Producto", SqlDbType.Int).Value = obj.Id_Producto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Proveedor", SqlDbType.Int).Value = obj.Id_Proveedor ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Detalle", SqlDbType.NVarChar, 255).Value = obj.Detalle ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Codigo_Producto", SqlDbType.NVarChar, 50).Value = obj.Codigo_Producto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Marca", SqlDbType.Int).Value = obj.Id_Marca ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Tipo_Producto", SqlDbType.Int).Value = obj.Id_Tipo_Producto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Modificador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado ?? (object)DBNull.Value;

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
                    mensaje = "Error al actualizar producto: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_PRODUCTOS
        public List<CE_PRODUCTO> LISTAR_PRODUCTOS(out int resultado, out string mensaje)
        {
            var lista = new List<CE_PRODUCTO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PRODUCTO_4_9_EXT", _CONEXION.abrirconexion()))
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
                            lista.Add(new CE_PRODUCTO
                            {
                                Id_Producto = dr["Id_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Producto"]),
                                Id_Proveedor = dr["Id_Proveedor"] is DBNull ? null : Convert.ToInt32(dr["Id_Proveedor"]),
                                Detalle = dr["Detalle"]?.ToString(),
                                Codigo_Producto = dr["Codigo_Producto"]?.ToString(),
                                Id_Marca = dr["Id_Marca"] is DBNull ? null : Convert.ToInt32(dr["Id_Marca"]),
                                Id_Tipo_Producto = dr["Id_Tipo_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Tipo_Producto"]),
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
                    mensaje = "Error al listar productos: " + ex.Message;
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

        #region FILTRAR_PRODUCTO_POR_PROVEEDOR
        public List<CE_PRODUCTO> FILTRAR_PRODUCTO_POR_PROVEEDOR(CE_PRODUCTO obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_PRODUCTO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PRODUCTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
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
                            lista.Add(new CE_PRODUCTO
                            {
                                Id_Producto = dr["Id_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Producto"]),
                                Id_Proveedor = dr["Id_Proveedor"] is DBNull ? null : Convert.ToInt32(dr["Id_Proveedor"]),
                                Detalle = dr["Detalle"]?.ToString(),
                                Codigo_Producto = dr["Codigo_Producto"]?.ToString(),
                                Id_Marca = dr["Id_Marca"] is DBNull ? null : Convert.ToInt32(dr["Id_Marca"]),
                                Id_Tipo_Producto = dr["Id_Tipo_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Tipo_Producto"]),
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
                    mensaje = "Error al filtrar productos por proveedor: " + ex.Message;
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

        #region BUSCAR_PRODUCTO_POR_ID
        public List<CE_PRODUCTO> BUSCAR_PRODUCTO_POR_ID(CE_PRODUCTO obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_PRODUCTO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PRODUCTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Producto", SqlDbType.Int).Value = obj.Id_Producto ?? (object)DBNull.Value;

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
                            lista.Add(new CE_PRODUCTO
                            {
                                Id_Producto = dr["Id_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Producto"]),
                                Id_Proveedor = dr["Id_Proveedor"] is DBNull ? null : Convert.ToInt32(dr["Id_Proveedor"]),
                                Detalle = dr["Detalle"]?.ToString(),
                                Codigo_Producto = dr["Codigo_Producto"]?.ToString(),
                                Id_Marca = dr["Id_Marca"] is DBNull ? null : Convert.ToInt32(dr["Id_Marca"]),
                                Id_Tipo_Producto = dr["Id_Tipo_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Tipo_Producto"]),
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
                    mensaje = "Error al consultar producto por ID: " + ex.Message;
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
