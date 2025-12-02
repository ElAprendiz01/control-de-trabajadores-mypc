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
    public class CN_ESTADO
    {
        private readonly CD_ESTADOS _cdEstado;

        public CN_ESTADO(IConfiguration configuration)
        {
            _cdEstado = new CD_ESTADOS(configuration);
        }

        // Método para insertar con resultado de SP
        public void INSERTAR_ESTADO(CE_ESTADO obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Asignar valores de auditoría antes del intento de ejecución
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdEstado.INSERTAR_ESTADO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el estado: " + ex.Message;
            }
        }

        // Método para actualizar con resultado de SP
        public void ACTUALIZAR_ESTADO(CE_ESTADO obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdEstado.ACTUALIZAR_ESTADO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar el estado: " + ex.Message;
            }
        }

        // Método para listar todos
        public List<CE_ESTADO> LISTAR_ESTADOS(out int resultado, out string mensaje)
        {
            try
            {
                return _cdEstado.LISTAR_ESTADO(out  resultado, out  mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar los estados: " + ex.Message);
            }
        }

        // Método para filtrar por nombre
        public List<CE_ESTADO> FILTRAR_ESTADOS(CE_ESTADO obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdEstado.FILTRAR_ESTADO(obj ,out  resultado, out  mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar los estados: " + ex.Message);
            }
        }

        // Método para buscar por ID
        public List<CE_ESTADO> BUSCAR_ESTADO_POR_ID(CE_ESTADO obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdEstado.BUSCAR_ESTADO_POR_ID(obj , out  resultado, out  mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar el estado por ID: " + ex.Message);
            }
        }
    }
}