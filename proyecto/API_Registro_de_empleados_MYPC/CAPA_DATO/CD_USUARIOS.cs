using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using CAPA_ENTIDAD;

namespace CAPA_DATO
{
    public class CD_USUARIOS
    {
        private readonly CD_CONEXION _CONEXION;
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();

        public CD_USUARIOS(IConfiguration configuration)
        {
            _CONEXION = new CD_CONEXION(configuration);
        }

        #region INSERTAR_USUARIO
        public void INSERTAR_USUARIO(CE_USUARIOS OBJ)
        {
            using (var cmd = new SqlCommand("SP_USUARIOS", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = OBJ.Usuario ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = OBJ.Contrasena ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = OBJ.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = OBJ.Id_Rol ?? (object)DBNull.Value;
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
                    throw new Exception($"Error al insertar usuario: {ex.Message}");
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region ACTUALIZAR_USUARIO
        public void ACTUALIZAR_USUARIO(CE_USUARIOS OBJ)
        {
            using (var cmd = new SqlCommand("SP_USUARIOS", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Usuario", SqlDbType.Int).Value = OBJ.Id_Usuario ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = OBJ.Usuario ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = OBJ.Contrasena ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = OBJ.Id_Persona ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = OBJ.Id_Rol ?? (object)DBNull.Value;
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
                    throw new Exception($"Error al actualizar el usuario: {ex.Message}");
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_USUARIO
        public List<CE_USUARIOS> LISTAR_USUARIO()
        {
            var lista_usuarios = new List<CE_USUARIOS>();
            using (var cmd = new SqlCommand("SP_USUARIOS", _CONEXION.abrirconexion()))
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
                                lista_usuarios.Add(new CE_USUARIOS
                                {
                                    Id_Usuario = dr["Id_Usuario"] is DBNull ? null : Convert.ToInt32(dr["Id_Usuario"]),
                                    Usuario = dr["Usuario"]?.ToString(),
                                    Contrasena = dr["Contrasena"]?.ToString(),
                                    Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                    Id_Rol = dr["Id_Rol"] is DBNull ? null : Convert.ToInt32(dr["Id_Rol"]),
                                    Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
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
                        throw new Exception($"Error al listar los usuarios: {ex.Message}");
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista_usuarios;
        }
        #endregion

        #region FILTRAR_USUARIO
        public List<CE_USUARIOS> FILTRAR_USUARIO(CE_USUARIOS obj)
        {
            var lista_usuarios = new List<CE_USUARIOS>();
            using (var cmd = new SqlCommand("SP_USUARIOS", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = obj.Usuario ?? (object)DBNull.Value;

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
                                lista_usuarios.Add(new CE_USUARIOS
                                {
                                    Id_Usuario = dr["Id_Usuario"] is DBNull ? null : Convert.ToInt32(dr["Id_Usuario"]),
                                    Usuario = dr["Usuario"]?.ToString(),
                                    Contrasena = dr["Contrasena"]?.ToString(),
                                    Id_Persona = dr["Id_Persona"] is DBNull ? null : Convert.ToInt32(dr["Id_Persona"]),
                                    Id_Rol = dr["Id_Rol"] is DBNull ? null : Convert.ToInt32(dr["Id_Rol"]),
                                    Fecha_Creacion = dr["Fecha_Creacion"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["Fecha_Creacion"]),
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
                        throw new Exception($"Error al filtrar usuarios: {ex.Message}");
                    }
                    finally
                    {
                        cmd.Parameters.Clear();
                        _CONEXION.Cerrarconexion();
                    }
                }
            }
            return lista_usuarios;
        }
        #endregion

    }
}