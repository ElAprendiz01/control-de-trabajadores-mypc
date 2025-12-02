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
    public class CN_ROLES
    {
        private readonly CD_ROLES _cdRol;

        public CN_ROLES(IConfiguration configuration)
        {
            _cdRol = new CD_ROLES(configuration);
        }

        // Método para insertar rol
        public void INSERTAR_ROL(CE_ROLES obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdRol.INSERTAR_ROL(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el rol: " + ex.Message;
            }
        }

        // Método para actualizar rol
        public void ACTUALIZAR_ROL(CE_ROLES obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdRol.ACTUALIZAR_ROL(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar el rol: " + ex.Message;
            }
        }

        // Método para listar todos los roles
        public List<CE_ROLES> LISTAR_ROLES(out int resultado, out string mensaje)
        {
            try
            {
                return _cdRol.LISTAR_ROLES(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar los roles: " + ex.Message);
            }
        }

        // Método para filtrar roles por nombre
        public List<CE_ROLES> FILTRAR_ROLES_POR_NOMBRE(CE_ROLES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdRol.FILTRAR_ROLES_POR_NOMBRE(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar los roles: " + ex.Message);
            }
        }

        // Método para buscar rol por ID
        public List<CE_ROLES> BUSCAR_ROL_POR_ID(CE_ROLES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdRol.BUSCAR_ROL_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar el rol por ID: " + ex.Message);
            }
        }

    }
}