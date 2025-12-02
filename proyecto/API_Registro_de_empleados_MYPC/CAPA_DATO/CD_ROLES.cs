using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using CAPA_ENTIDAD;

namespace CAPA_DATO
{
    public class CD_ROLES
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_ROLES(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region INSERTAR_ROL
        public void INSERTAR_ROL(CE_ROLES OBJ)
        {
            using (var cmd = new SqlCommand("SP_ROLES", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = OBJ.Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = OBJ.Id_Creador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = OBJ.Id_Modificador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = OBJ.Id_Estado ?? (object)DBNull.Value;
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();
                    int resultado = Convert.ToInt32(cmd.Parameters["@O_Numero"].Value);
                    string mensaje = cmd.Parameters["@O_Msg"].Value.ToString();

                    if (resultado != 0)
                        throw new Exception($"Error desde SP: {mensaje}");
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al insertar el rol: {ex.Message}");
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_ROL
        public void ACTUALIZAR_ROL(CE_ROLES OBJ)
        {
            using (var cmd = new SqlCommand("SP_ROLES", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = OBJ.Id_Rol ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = OBJ.Nombre ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = OBJ.Id_Modificador ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = OBJ.Id_Estado ?? (object)DBNull.Value;
                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.VarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();
                    int resultado = Convert.ToInt32(cmd.Parameters["@O_Numero"].Value);
                    string mensaje = cmd.Parameters["@O_Msg"].Value.ToString();

                    if (resultado != 0)
                        throw new Exception($"Error desde SP: {mensaje}");
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al actualizar el rol: {ex.Message}");
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_ROL
        public List<CE_ROLES> LISTAR_ROL()
        {
            var lista_roles = new List<CE_ROLES>();
            using (var cmd = new SqlCommand("SP_ROLES", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;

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
                                lista_roles.Add(new CE_ROLES
                                {
                                    Id_Rol = dr["Id_Rol"] is DBNull ? null : Convert.ToInt32(dr["Id_Rol"]),
                                    Nombre = dr["Nombre"]?.ToString(),
                                    Fecha_Creacion = dr["Fecha_creación"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_creación"]),
                                    Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                    Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                    Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                    Id_Estado = dr["Id_Estado"] is DBNull ? null : Convert.ToInt32(dr["Id_Estado"])
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error al listar roles: {ex.Message}");
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista_roles;
        }
        #endregion

        #region FILTRAR_ROL
        public List<CE_ROLES> FILTRAR_ROL(CE_ROLES obj)
        {
            var lista_roles = new List<CE_ROLES>();
            using (var cmd = new SqlCommand("SP_ROLES", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = obj.Nombre ?? (object)DBNull.Value;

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
                                lista_roles.Add(new CE_ROLES
                                {
                                    Id_Rol = dr["Id_Rol"] is DBNull ? null : Convert.ToInt32(dr["Id_Rol"]),
                                    Nombre = dr["Nombre"]?.ToString(),
                                    Fecha_Creacion = dr["Fecha_creación"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_creación"]),
                                    Fecha_Modificacion = dr["Fecha_Modificacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Modificacion"]),
                                    Id_Creador = dr["Id_Creador"] is DBNull ? null : Convert.ToInt32(dr["Id_Creador"]),
                                    Id_Modificador = dr["Id_Modificador"] is DBNull ? null : Convert.ToInt32(dr["Id_Modificador"]),
                                    Id_Estado = dr["Id_Estado"] is DBNull ? null : Convert.ToInt32(dr["Id_Estado"])
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error al filtrar roles: {ex.Message}");
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista_roles;
        }
        #endregion

    }
}