using System;
using System.Collections.Generic;
using CAPA_ENTIDAD;
using CAPA_DATO;
using Microsoft.Extensions.Configuration;

namespace CAPA_NEGOCIO
{
    public class CN_DATOS_PERSONALES
    {
        private readonly CD_DATOS_PERSONALES _cdDatos;

        public CN_DATOS_PERSONALES(IConfiguration configuration)
        {
            _cdDatos = new CD_DATOS_PERSONALES(configuration);
        }

        public void INSERTAR_DATOS_PERSONALES(CE_DATOS_PERSONALES obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Trazabilidad interna
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdDatos.INSERTAR_DATOS_PERSONALES(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar los datos personales: " + ex.Message;
            }
        }

        public void ACTUALIZAR_DATOS_PERSONALES(CE_DATOS_PERSONALES obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdDatos.ACTUALIZAR_DATOS_PERSONALES(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar los datos personales: " + ex.Message;
            }
        }
        public List<CE_DATOS_PERSONALES> LISTAR_DATOS_PERSONALES(out int resultado, out string mensaje)
        {
            try
            {
                return _cdDatos.LISTAR_DATOS_PERSONALES(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar datos personales: " + ex.Message);
            }
        }

        public List<CE_DATOS_PERSONALES> FILTRAR_DATOS_PERSONALES(CE_DATOS_PERSONALES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdDatos.FILTRAR_DATOS_PERSONALES(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar datos personales: " + ex.Message);
            }
        }

        public List<CE_DATOS_PERSONALES> BUSCAR_DATOS_PERSONALES_POR_ID(CE_DATOS_PERSONALES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdDatos.BUSCAR_DATOS_PERSONALES_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar datos personales por ID: " + ex.Message);
            }
        }
    }
}