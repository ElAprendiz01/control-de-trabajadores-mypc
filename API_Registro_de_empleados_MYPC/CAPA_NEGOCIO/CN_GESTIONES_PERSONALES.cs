using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace CAPA_NEGOCIO
{
    public class CN_GESTIONES_PERSONALES
    {
        private readonly CD_GESTIONES_PESONALES _cdGestion;

        public CN_GESTIONES_PERSONALES(IConfiguration configuration)
        {
            _cdGestion = new CD_GESTIONES_PESONALES(configuration);
        }

        // Método para insertar
        public void INSERTAR_GESTION_PERSONAL(CE_GESTIONES_PERSONALES obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdGestion.INSERTAR_GESTION_PERSONAL(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar la gestión personal: " + ex.Message;
            }
        }

        // Método para actualizar
        public void ACTUALIZAR_GESTION_PERSONAL(CE_GESTIONES_PERSONALES obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdGestion.ACTUALIZAR_GESTION_PERSONAL(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar la gestión personal: " + ex.Message;
            }
        }

        // Método para listar
        public List<CE_GESTIONES_PERSONALES> LISTAR_GESTION_PERSONAL(out int resultado, out string mensaje)
        {
            try
            {
                return _cdGestion.LISTAR_GESTION_PERSONAL(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al listar las gestiones personales: " + ex.Message;
                return new List<CE_GESTIONES_PERSONALES>();
            }
        }

        // Método para buscar por ID
        public List<CE_GESTIONES_PERSONALES> BUSCAR_GESTION_POR_ID(CE_GESTIONES_PERSONALES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdGestion.BUSCAR_GESTION_PERSONAL_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al consultar la gestión personal por ID: " + ex.Message;
                return new List<CE_GESTIONES_PERSONALES>();
            }
        }

        // Método para filtrar por persona
        public List<CE_GESTIONES_PERSONALES> FILTRAR_GESTION_PERSONAL(CE_GESTIONES_PERSONALES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdGestion.FILTRAR_GESTION_PERSONAL(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al filtrar las gestiones personales: " + ex.Message;
                return new List<CE_GESTIONES_PERSONALES>();
            }
        }
    }
}