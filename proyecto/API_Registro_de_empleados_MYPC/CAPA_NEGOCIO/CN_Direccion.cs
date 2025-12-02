using System;
using System.Collections.Generic;
using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;

namespace CAPA_NEGOCIO
{
    public class CN_Direccion
    {
        private readonly CD_Direccion _cdDireccion;

        public CN_Direccion(IConfiguration configuration)
        {
            _cdDireccion = new CD_Direccion(configuration);
        }

        // Método para insertar dirección
        public void INSERTAR_DIRECCION(CE_Direccion obj,int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;
            try
            {
              
                _cdDireccion.INSERTAR_DIRECCION(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar la dirección: " + ex.Message;
            }
        }

        // Método para actualizar dirección
        public void ACTUALIZAR_DIRECCION(CE_Direccion obj,int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;
            try
            {
                _cdDireccion.ACTUALIZAR_DIRECCION(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar la dirección: " + ex.Message;
            }
        }

        // Método para listar todas las direcciones
        public List<CE_Direccion> LISTAR_DIRECCION(out int resultado, out string mensaje)
        {
            try
            {
                return _cdDireccion.LISTAR_DIRECCION(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar direcciones: " + ex.Message);
            }
        }

        // Método para filtrar por persona
        public List<CE_Direccion> FILTRAR_DIRECCION(CE_Direccion obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdDireccion.FILTRAR_DIRECCION(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar direcciones: " + ex.Message);
            }
        }

        // Método para buscar por Id_Direccion exacto
        public List<CE_Direccion> BUSCAR_DIRECCION_POR_ID(CE_Direccion obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdDireccion.BUSCAR_DIRECCION_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar dirección por ID: " + ex.Message);
            }
        }
    }
}