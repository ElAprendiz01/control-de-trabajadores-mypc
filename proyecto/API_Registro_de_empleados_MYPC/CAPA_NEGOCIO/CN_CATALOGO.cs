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
    public class CN_CATALOGO
    {
        private readonly CD_CATALOGO _cdCatalogo;

        public CN_CATALOGO(IConfiguration configuration)
        {
            _cdCatalogo = new CD_CATALOGO(configuration);
        }

        // Método para insertar
        public void INSERTAR_CATALOGO(CE_CATALOGO obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Auditoría interna: ambos valores iguales para inserción
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdCatalogo.INSERTAR_CATALOGO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el catálogo: " + ex.Message;
            }
        }

        public void ACTUALIZAR_CATALOGO(CE_CATALOGO obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Solo modificador es necesario para actualizar
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdCatalogo.ACTUALIZAR_CATALOGO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar el catálogo: " + ex.Message;
            }
        }
        // Método para listar
        public List<CE_CATALOGO> LISTAR_CATALOGO(out int resultado, out string mensaje)
        {
            try
            {
                return _cdCatalogo.LISTAR_CATALOGO(out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar los catálogos: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_CATALOGO> FILTRAR_CATALOGO(CE_CATALOGO OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdCatalogo.FILTRAR_CATALOGO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar catálogos: " + EX.Message);
            }
        }

        // Método para buscar por ID
        public List<CE_CATALOGO> BUSCAR_CATALOGO_POR_ID(CE_CATALOGO OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdCatalogo.BUSCAR_CATALOGO_POR_ID(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al buscar catálogo por ID: " + EX.Message);
            }
        }
    }
}