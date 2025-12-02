using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using CAPA_ENTIDAD;

namespace CAPA_DATO
{
    public class CD_ENTREGA_ITEM
    {
        private readonly CD_CONEXION _CONEXION; // instancia de la clase CD_CONEXION para manejar la conexión a la base de datos
        DataTable dt = new DataTable(); // objeto DataTable para almacenar los resultados de las consultas
        SqlCommand cmd = new SqlCommand(); // objeto SqlCommand para ejecutar comandos SQL
        SqlDataAdapter da = new SqlDataAdapter(); // objeto SqlDataAdapter para llenar el DataTable con los resultados de la consulta
        public CD_ENTREGA_ITEM(IConfiguration configuration) // constructor que recibe la configuración de la aplicación
        {
            _CONEXION = new CD_CONEXION(configuration); // inicializa la conexión a la base de datos
        }

        #region INSERTAR_ITEM
        public void INSERTAR_ITEM(CE_ENTREGA_ITEM obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_ITEM_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros de entrada
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Id_Item", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = obj.Id_Entrega ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Inventario", SqlDbType.Int).Value = obj.Id_Inventario ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = obj.Cantidad ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = obj.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Modificador ?? (object)DBNull.Value;

                // Parámetros de salida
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
                    mensaje = "Error al insertar ítem de entrega: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_ITEMS_POR_ENTREGA
        public List<CE_ENTREGA_ITEM> LISTAR_ITEMS(CE_ENTREGA_ITEM obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_ENTREGA_ITEM>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_ITEM_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = obj.Id_Entrega ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Item", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Inventario", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = DBNull.Value;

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
                            lista.Add(new CE_ENTREGA_ITEM
                            {
                                Id_Item = dr["Id_Item"] is DBNull ? null : Convert.ToInt32(dr["Id_Item"]),
                                Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                Id_Inventario = dr["Id_Inventario"] is DBNull ? null : Convert.ToInt32(dr["Id_Inventario"]),
                                Cantidad = dr["Cantidad"] is DBNull ? null : Convert.ToInt32(dr["Cantidad"])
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
                    mensaje = "Error al listar ítems por entrega: " + ex.Message;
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

        #region BUSCAR_ITEM_POR_ID
        public List<CE_ENTREGA_ITEM> BUSCAR_ITEM_POR_ID(CE_ENTREGA_ITEM obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_ENTREGA_ITEM>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_ENTREGA_ACTIVOS_ITEM_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;
                cmd.Parameters.Add("@Id_Item", SqlDbType.Int).Value = obj.Id_Item ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Entrega", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Inventario", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = DBNull.Value;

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
                            lista.Add(new CE_ENTREGA_ITEM
                            {
                                Id_Item = dr["Id_Item"] is DBNull ? null : Convert.ToInt32(dr["Id_Item"]),
                                Id_Entrega = dr["Id_Entrega"] is DBNull ? null : Convert.ToInt32(dr["Id_Entrega"]),
                                Id_Inventario = dr["Id_Inventario"] is DBNull ? null : Convert.ToInt32(dr["Id_Inventario"]),
                                Cantidad = dr["Cantidad"] is DBNull ? null : Convert.ToInt32(dr["Cantidad"])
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
                    mensaje = "Error al consultar ítem por ID: " + ex.Message;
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
