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
    public class CN_ACTIVOS_ASIGNADOS
    {
        private readonly CD_ACTIVOS_ASIGNADOS _cdActivo;

        public CN_ACTIVOS_ASIGNADOS(IConfiguration configuration)
        {
            _cdActivo = new CD_ACTIVOS_ASIGNADOS(configuration);
        }

        // Método para insertar
        public void INSERTAR_ACTIVO_ASIGNADO(CE_ACTIVOS_ASIGNADOS OBJ , int idUsuario, out int resultado, out string mensaje)
        {
            OBJ.Id_Creador = idUsuario;
            OBJ.Id_Modificador= idUsuario;
            try
            {
                _cdActivo.INSERTAR_ACTIVO_ASIGNADO(OBJ, out  resultado, out  mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al insertar el activo asignado: " + EX.Message);
            }
        }

        // Método para actualizar
        public void ACTUALIZAR_ACTIVO_ASIGNADO(CE_ACTIVOS_ASIGNADOS OBJ, int idUsuario, out int resultado, out string mensaje)
        {

            OBJ.Id_Modificador = idUsuario;
            try
            {
                _cdActivo.ACTUALIZAR_ACTIVO_ASIGNADO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al actualizar el activo asignado: " + EX.Message);
            }
        }

        // Método para listar
        public List<CE_ACTIVOS_ASIGNADOS> LISTAR_ACTIVOS_ASIGNADOS( out int resultado, out string mensaje)
        {
            try
            {
                return _cdActivo.LISTAR_ACTIVOS_ASIGNADOS(out resultado, out mensaje );
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar los activos asignados: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_ACTIVOS_ASIGNADOS> FILTRAR_ACTIVOS_ASIGNADOS(CE_ACTIVOS_ASIGNADOS OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdActivo.FILTRAR_ACTIVOS_ASIGNADOS(OBJ, out  resultado, out  mensaje );
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar activos asignados: " + EX.Message);
            }
        }
        public List<CE_ACTIVOS_ASIGNADOS> FILTRAR_por_ID_ACTIVOS_ASIGNADOS(CE_ACTIVOS_ASIGNADOS OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdActivo.ASIGNACION_DE_ACTIVOFILTRO_POR_ID(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)    
            {
                throw new Exception("Error al filtrar activos asignados: " + EX.Message);
            }
        }
       
    }
}