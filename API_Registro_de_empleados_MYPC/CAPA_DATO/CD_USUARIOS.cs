using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using CAPA_ENTIDAD;
using System.Data.Common;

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
        public void INSERTAR_USUARIO(CE_USUARIOS obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_USUARIOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = obj.Usuario ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = obj.Contrasena ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = obj.Id_Rol;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = obj.Id_Creador;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Creador; // Para inserción, ambos iguales
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado;

                cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                try
                {
                    cmd.ExecuteNonQuery();

                    resultado = Convert.ToInt32(cmd.Parameters["@O_Numero"].Value);
                    mensaje = Convert.ToString(cmd.Parameters["@O_Msg"].Value);
                }
                catch (Exception ex)
                {
                   throw new Exception($"Error al validar usuario: {ex.Message}", ex);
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
        public void ACTUALIZAR_USUARIO(CE_USUARIOS obj, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_USUARIOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@Id_Usuario", SqlDbType.Int).Value = obj.Id_Usuario;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = obj.Usuario ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = obj.Contrasena ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = obj.Id_Persona;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = obj.Id_Rol;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = obj.Id_Modificador;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = obj.Id_Estado;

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
                    mensaje = "Error al actualizar usuario: " + ex.Message;
                }
                finally
                {
                    cmd.Parameters.Clear();
                    _CONEXION.Cerrarconexion();
                }
            }
        }
        #endregion

        #region LISTAR_USUARIOS
        public List<CE_USUARIOS> LISTAR_USUARIOS(out int resultado, out string mensaje)
        {
            var lista = new List<CE_USUARIOS>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_USUARIOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 3;

                // Parámetros no requeridos para esta acción
                cmd.Parameters.Add("@Id_Usuario", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = DBNull.Value;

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
                            lista.Add(new CE_USUARIOS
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

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al listar usuarios: " + ex.Message;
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

        #region FILTRAR_USUARIOS_POR_NOMBRE
        public List<CE_USUARIOS> FILTRAR_USUARIOS_POR_NOMBRE(CE_USUARIOS obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_USUARIOS>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_USUARIOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 4;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = obj.Usuario ?? (object)DBNull.Value;

                // Otros parámetros no requeridos
                cmd.Parameters.Add("@Id_Usuario", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = DBNull.Value;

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
                            lista.Add(new CE_USUARIOS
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

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al filtrar usuarios: " + ex.Message;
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

        #region BUSCAR_USUARIO_POR_ID
        public List<CE_USUARIOS> BUSCAR_USUARIO_POR_ID(CE_USUARIOS obj, out int resultado, out string mensaje)
        {
            var lista = new List<CE_USUARIOS>();
            resultado = -1;
            mensaje = "Sin respuesta del procedimiento.";

            using (var cmd = new SqlCommand("SP_TBL_USUARIOS_4_9_EXT", _CONEXION.abrirconexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 5;
                cmd.Parameters.Add("@Id_Usuario", SqlDbType.Int).Value = obj.Id_Usuario ?? (object)DBNull.Value;

                // Otros parámetros no requeridos
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Persona", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Rol", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Creador", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Modificador", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Id_Estado", SqlDbType.Int).Value = DBNull.Value;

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
                            lista.Add(new CE_USUARIOS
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

                    resultado = cmd.Parameters["@O_Numero"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@O_Numero"].Value)
                        : -999;

                    mensaje = cmd.Parameters["@O_Msg"].Value?.ToString() ?? "Mensaje no disponible.";
                }
                catch (Exception ex)
                {
                    resultado = -1;
                    mensaje = "Error al buscar usuario por ID: " + ex.Message;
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

        #region LoginUser
        public void Loggear_Usuario(string usuario, string contrasena, out int resultado, out string mensaje)
        {
            cmd.Connection = _CONEXION.abrirconexion();
            cmd.CommandText = "SP_TBL_USUARIOS_4_9_EXT"; // nombre correcto del SP
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 6; // acción de login
            cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = usuario;
            cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 255).Value = contrasena;

            cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

            try
            {
                cmd.ExecuteNonQuery();
                resultado = Convert.ToInt32(cmd.Parameters["@O_Numero"].Value);
                mensaje = Convert.ToString(cmd.Parameters["@O_Msg"].Value);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al validar usuario: {ex.Message}", ex);
            }
            finally
            {
                cmd.Parameters.Clear();
                cmd.Connection = _CONEXION.Cerrarconexion();
            }
        }
        #endregion

        public UsuarioDTO Get_User(string usuario,  out string mensaje, out int resultado)
        {
            UsuarioDTO loginUser = null;

            cmd.Connection = _CONEXION.abrirconexion();
            cmd.CommandText = "SP_TBL_USUARIOS_4_9_EXT";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Accion", SqlDbType.Int).Value = 6;
            cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = usuario;

            cmd.Parameters.Add("@O_Numero", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@O_Msg", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

            da.SelectCommand = cmd;
            var tabla = new DataTable();

            try
            {
                da.Fill(tabla);
                resultado = Convert.ToInt32(cmd.Parameters["@O_Numero"].Value);
                mensaje = Convert.ToString(cmd.Parameters["@O_Msg"].Value);

                if (tabla.Rows.Count == 0)
                    return null;

                DataRow dr = tabla.Rows[0];
                loginUser = new UsuarioDTO
                {
                    Id_Persona = dr["Id_Persona"] is DBNull ? 0 : Convert.ToInt32(dr["Id_Persona"]),
                    Usuario = dr["Usuario"]?.ToString() ?? "",
                    Contrasena = dr["Contrasena"]?.ToString() ?? "",
                    Id_rol = dr.Table.Columns.Contains("Id_Rol") && dr["Id_Rol"] is not DBNull ? Convert.ToInt32(dr["Id_Rol"]) : 0,
                    Id_Estado = dr.Table.Columns.Contains("Id_Estado") && dr["Id_Estado"] is not DBNull ? Convert.ToInt32(dr["Id_Estado"]) : 0,
                    Id_Creador = dr.Table.Columns.Contains("Id_Creador") && dr["Id_Creador"] is not DBNull ? Convert.ToInt32(dr["Id_Creador"]) : null,
                    Id_Modificador = dr.Table.Columns.Contains("Id_Modificador") && dr["Id_Modificador"] is not DBNull ? Convert.ToInt32(dr["Id_Modificador"]) : null,
                    Rol = dr.Table.Columns.Contains("Rol") && dr["Rol"] is not DBNull ? dr["Rol"].ToString() : ""
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario: {ex.Message}", ex);
            }
            finally
            {
                cmd.Parameters.Clear();
                cmd.Connection = _CONEXION.Cerrarconexion();
            }

            return loginUser;
        }

    }
}