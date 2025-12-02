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
    public  class CD_INVENTARIO
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_INVENTARIO(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region LISTAR_INVENTARIO
        public List<CE_INVENTARIO> LISTAR_INVENTARIO(out int resultado, out string mensaje)
        {
            var lista_inventario = new List<CE_INVENTARIO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_INVENTARIO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Inventario", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Producto", SqlDbType.Int).Value = DBNull.Value;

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
                            lista_inventario.Add(new CE_INVENTARIO
                            {
                                Id_Inventario = dr["Id_Inventario"] is DBNull ? null : Convert.ToInt32(dr["Id_Inventario"]),
                                Id_Producto = dr["Id_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Producto"]),
                                Cantidad = dr["Cantidad"] is DBNull ? null : Convert.ToInt32(dr["Cantidad"]),
                                Fecha_Vencimiento = dr["Fecha_Vencimiento"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Vencimiento"]),
                                Fecha_Ingreso = dr["Fecha_Ingreso"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Ingreso"]),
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
                    mensaje = "Error al listar inventario: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return lista_inventario;
            }
        }
        #endregion

        #region FILTRAR_INVENTARIO
        public List<CE_INVENTARIO> FILTRAR_INVENTARIO(CE_INVENTARIO obj, out int resultado, out string mensaje)
        {
            var lista_inventario = new List<CE_INVENTARIO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_INVENTARIO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Producto", SqlDbType.Int).Value = obj.Id_Producto ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Inventario", SqlDbType.Int).Value = DBNull.Value;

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
                            lista_inventario.Add(new CE_INVENTARIO
                            {
                                Id_Inventario = dr["Id_Inventario"] is DBNull ? null : Convert.ToInt32(dr["Id_Inventario"]),
                                Id_Producto = dr["Id_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Producto"]),
                                Cantidad = dr["Cantidad"] is DBNull ? null : Convert.ToInt32(dr["Cantidad"]),
                                Fecha_Vencimiento = dr["Fecha_Vencimiento"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Vencimiento"]),
                                Fecha_Ingreso = dr["Fecha_Ingreso"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Ingreso"]),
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
                    mensaje = "Error al filtrar inventario: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return lista_inventario;
            }
        }
        #endregion

        #region BUSCAR_INVENTARIO_POR_ID
        public List<CE_INVENTARIO> BUSCAR_INVENTARIO_POR_ID(CE_INVENTARIO obj, out int resultado, out string mensaje)
        {
            var lista_inventario = new List<CE_INVENTARIO>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_INVENTARIO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;
                cmd.Parameters.Add("@Id_Inventario", SqlDbType.Int).Value = obj.Id_Inventario ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Producto", SqlDbType.Int).Value = DBNull.Value;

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
                            lista_inventario.Add(new CE_INVENTARIO
                            {
                                Id_Inventario = dr["Id_Inventario"] is DBNull ? null : Convert.ToInt32(dr["Id_Inventario"]),
                                Id_Producto = dr["Id_Producto"] is DBNull ? null : Convert.ToInt32(dr["Id_Producto"]),
                                Cantidad = dr["Cantidad"] is DBNull ? null : Convert.ToInt32(dr["Cantidad"]),
                                Fecha_Vencimiento = dr["Fecha_Vencimiento"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Vencimiento"]),
                                Fecha_Ingreso = dr["Fecha_Ingreso"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Ingreso"]),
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
                    mensaje = "Error al buscar inventario por ID: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }

                return lista_inventario;
            }
        }
        #endregion
    }
}
