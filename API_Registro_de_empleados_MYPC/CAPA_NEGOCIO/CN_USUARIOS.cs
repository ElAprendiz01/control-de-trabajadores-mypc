using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;

namespace CAPA_NEGOCIO
{
    public class CN_USUARIOS
    {
        private readonly CD_USUARIOS _cdUsuario;

        public CN_USUARIOS(IConfiguration configuration)
        {
            _cdUsuario = new CD_USUARIOS(configuration);
        }
        // Método para insertar usuario
        public void INSERTAR_USUARIO(CE_USUARIOS obj,  out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Inicializando inserción.";

            if (obj == null)
            {
                mensaje = "Objeto usuario nulo.";
                return;
            }

           

            try
            {
                _cdUsuario.INSERTAR_USUARIO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el usuario: " + ex.Message;
            }
        }

        // Método para actualizar usuario
        public void ACTUALIZAR_USUARIO(CE_USUARIOS obj, int idUsuario, out int resultado, out string mensaje)
        {
            resultado = -1;
            mensaje = "Inicializando actualización.";

            if (obj == null)
            {
                mensaje = "Objeto usuario nulo.";
                return;
            }

            obj.Id_Modificador = idUsuario;

            try
            {
                _cdUsuario.ACTUALIZAR_USUARIO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar el usuario: " + ex.Message;
            }
        }

        // Método para listar todos los usuarios
        public List<CE_USUARIOS> LISTAR_USUARIOS(out int resultado, out string mensaje)
        {
            try
            {
                return _cdUsuario.LISTAR_USUARIOS(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al listar usuarios: " + ex.Message;
                return new List<CE_USUARIOS>();
            }
        }

        // Método para filtrar usuarios
        public List<CE_USUARIOS> FILTRAR_USUARIOS_NOMBRE(CE_USUARIOS obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdUsuario.FILTRAR_USUARIOS_POR_NOMBRE(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al filtrar usuarios: " + ex.Message;
                return new List<CE_USUARIOS>();
            }
        }

        // Método para buscar usuario por ID
        public List<CE_USUARIOS> BUSCAR_USUARIO_POR_ID(CE_USUARIOS obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdUsuario.BUSCAR_USUARIO_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al buscar usuario por ID: " + ex.Message;
                return new List<CE_USUARIOS>();
            }
        }
        public void CN_Login_Usuario(string usuario, string contrasena, out int resultado, out string mensaje)
        {
            _cdUsuario.Loggear_Usuario(usuario, contrasena, out resultado, out mensaje);
        }

        public UsuarioDTO CN_ObtenerUsuario(string usuario,  out string mensaje, out int resultado)
        {
            return _cdUsuario.Get_User(usuario, out mensaje, out resultado);
        }


    }
}