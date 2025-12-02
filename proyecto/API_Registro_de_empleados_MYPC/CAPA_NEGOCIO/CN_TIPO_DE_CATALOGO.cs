using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CAPA_DATO;
using CAPA_NEGOCIO;
using Microsoft.Extensions.Configuration;

namespace CAPA_NEGOCIO
{
    public class CN_TIPO_CATALOGO
    {
        private readonly CD_TIPO_CATALOGO _cdTipoCatalogo;

        public CN_TIPO_CATALOGO(IConfiguration configuration)
        {
            _cdTipoCatalogo = new CD_TIPO_CATALOGO(configuration);
        }

        // Método para insertar
        public void INSERTAR_TIPO_CATALOGO(CE_TIPO_CATALOGO obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Asignación de auditoría
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdTipoCatalogo.INSERTAR_TIPO_CATALOGO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el tipo de catálogo: " + ex.Message;
            }
        }

        public void ACTUALIZAR_TIPO_CATALOGO(CE_TIPO_CATALOGO obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Solo se actualiza el modificador
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdTipoCatalogo.ACTUALIZAR_TIPO_CATALOGO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar el tipo de catálogo: " + ex.Message;
            }
        }

        // Método para listar
        public List<CE_TIPO_CATALOGO> LISTAR_TIPO_CATALOGO(out int resultado, out string mensaje)
        {
            try
            {
                return _cdTipoCatalogo.LISTAR_TIPO_CATALOGO(out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar los tipos de catálogo: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_TIPO_CATALOGO> FILTRAR_TIPO_CATALOGO(CE_TIPO_CATALOGO OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdTipoCatalogo.FILTRAR_TIPO_CATALOGO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar los tipos de catálogo: " + EX.Message);
            }
        }
        public List<CE_TIPO_CATALOGO> FILTRAR_TIPO_CATALOGO_POR_ID(CE_TIPO_CATALOGO OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdTipoCatalogo.BUSCAR_TIPO_CATALOGO_POR_ID(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar los tipos de catálogo por nombre: " + EX.Message);
            }
        }
    }
}