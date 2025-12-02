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
    public class CD_Puesto
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable Tabla = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();
        public CD_Puesto(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region Insertar_Puesto
        public void Insertar_Puesto(CE_Puesto Obj, out int resultado, out string mensaje)
        {

            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            cmd.Connection = _CONEXION.abrirconexion();
            cmd.CommandText = "SP_TBL_PUESTO_4_9_EXT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Accion ", SqlDbType.Int).Value = "1";
            cmd.Parameters.Add("@Nombre ", SqlDbType.NVarChar,50).Value = Obj.Nombre;
            cmd.Parameters.Add("@Descripcion ", SqlDbType.NVarChar,150).Value = Obj.Descripcion;
            cmd.Parameters.Add("@Salario ", SqlDbType.Decimal).Value = Obj.Salario;
            cmd.Parameters.Add("@Id_Departamento  ", SqlDbType.Int).Value = Obj.Id_Departamento;
            cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = Obj.Id_Creador;
            cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = Obj.Id_Creador;
            cmd.Parameters.Add("@Id_Estado  ", SqlDbType.Int).Value = Obj.Id_Estado;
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
                mensaje = "Error al insertar el estado: " + ex.Message;
            }
            finally
            {
                cmd.Parameters.Clear();
                cmd.Connection = _CONEXION.Cerrarconexion();
            }
        }

        #endregion Insertar_Puesto

        #region Actualizar_Puesto
        public void Actualizar_Puesto(CE_Puesto Obj, out int resultado, out string mensaje)
        {

            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            cmd.Connection = _CONEXION.abrirconexion();
            cmd.CommandText = "SP_TBL_PUESTO_4_9_EXT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Accion ", SqlDbType.Int).Value = "2";
            cmd.Parameters.Add("@Id_Puesto", SqlDbType.Int).Value = Obj.Id_Puesto;
            cmd.Parameters.Add("@Nombre ", SqlDbType.NVarChar, 50).Value = Obj.Nombre;
            cmd.Parameters.Add("@Descripcion ", SqlDbType.NVarChar, 150).Value = Obj.Descripcion;
            cmd.Parameters.Add("@Salario ", SqlDbType.Decimal).Value = Obj.Salario;
            cmd.Parameters.Add("@Id_Departamento  ", SqlDbType.Int).Value = Obj.Id_Departamento;

            cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = Obj.Id_Modificador;
            cmd.Parameters.Add("@Id_Estado  ", SqlDbType.Int).Value = Obj.Id_Estado;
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
                mensaje = "Error al insertar el estado: " + ex.Message;
            }
            finally
            {
                cmd.Parameters.Clear();
                cmd.Connection = _CONEXION.Cerrarconexion();
            }
        }

        #endregion Actualizar_Puesto




        #region LISTAR_PUESTO
        public List<CE_Puesto> LISTAR_PUESTO(out int resultado, out string mensaje)
        {
            var lista_puesto = new List<CE_Puesto>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PUESTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Acción 3 = listado general
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;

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
                            lista_puesto.Add(new CE_Puesto
                            {
                                Id_Puesto = dr["Id_Puesto"] is DBNull ? null : Convert.ToInt32(dr["Id_Puesto"]),
                                Nombre = dr["Nombre"] is DBNull ? null : dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"] is DBNull ? null : dr["Descripcion"].ToString(),
                                Salario = dr["Salario"] is DBNull ? null : Convert.ToDecimal(dr["Salario"]),
                                Id_Departamento = dr["Id_Departamento"] is DBNull ? null : Convert.ToInt32(dr["Id_Departamento"]),
                                Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? null : Convert.ToDateTime(dr["Fecha_Creacion"]),
                                Fecha_Modificacion= dr["Fecha_Modificacion"] is DBNull ? null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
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
                    mensaje = "Error al listar puestos: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista_puesto;
        }
        #endregion

        #region FILTRAR_PUESTO
        public List<CE_Puesto> FILTRAR_PUESTO(CE_Puesto obj, out int resultado, out string mensaje)
        {
            var lista_puesto = new List<CE_Puesto>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_PUESTO_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = obj.Nombre ?? (object)DBNull.Value;

           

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
                            lista_puesto.Add(new CE_Puesto
                            {
                                Id_Puesto = dr["Id_Puesto"] is DBNull ? null : Convert.ToInt32(dr["Id_Puesto"]),
                                Nombre = dr["Nombre"] is DBNull ? null : dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"] is DBNull ? null : dr["Descripcion"].ToString(),
                                Salario = dr["Salario"] is DBNull ? null : Convert.ToDecimal(dr["Salario"]),
                                Id_Departamento = dr["Id_Departamento"] is DBNull ? null : Convert.ToInt32(dr["Id_Departamento"]),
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
                    mensaje = "Error al filtrar puestos: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }

            return lista_puesto;
        }
        #endregion


        #region Buscar_Puesto_Por_Id
        public List<CE_Puesto> Buscar_Puesto_Por_Id(CE_Puesto Obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";
            List<CE_Puesto> listaPuestos = new List<CE_Puesto>();

            cmd.Connection = _CONEXION.abrirconexion();
            cmd.CommandText = "SP_TBL_PUESTO_4_9_EXT";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
            cmd.Parameters.Add("@Id_Puesto", SqlDbType.Int).Value = Obj.Id_Puesto ?? (object)DBNull.Value;

            cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

            try
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable tabla = new DataTable();
                    da.Fill(tabla);

                    foreach (DataRow dr in tabla.Rows)
                    {
                        listaPuestos.Add(new CE_Puesto
                        {
                            Id_Puesto = dr["Id_Puesto"] is DBNull ? null : Convert.ToInt32(dr["Id_Puesto"]),
                            Nombre = dr["Nombre"]?.ToString(),
                            Descripcion = dr["Descripcion"]?.ToString(),
                            Salario = dr["Salario"] is DBNull ? (decimal?)null : Convert.ToDecimal(dr["Salario"]),
                            Id_Departamento = dr["Id_Departamento"] is DBNull ? null : Convert.ToInt32(dr["Id_Departamento"]),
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
                mensaje = "Error al buscar puesto por ID: " + ex.Message;
            }
            finally
            {
                cmd.Parameters.Clear();
                cmd.Connection = _CONEXION.Cerrarconexion();
            }

            return listaPuestos;
        }
        #endregion Buscar_Puesto_Por_Id
    }
}
