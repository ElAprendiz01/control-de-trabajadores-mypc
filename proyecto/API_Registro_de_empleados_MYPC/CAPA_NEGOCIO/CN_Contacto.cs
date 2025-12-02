using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_NEGOCIO
{
    public class CN_Contacto
    {
        private readonly CD_Contacto _cdContacto;

        public CN_Contacto(IConfiguration configuration)
        {
            _cdContacto = new CD_Contacto(configuration);
        }

        // Método para insertar
        public void INSERTAR_CONTACTO(CE_Contacto OBJ, int idUsuario, out int resultado, out string mensaje)
        {
            OBJ.Id_Creador = idUsuario;
            OBJ.Id_Modificador = idUsuario;
            try
            {
                _cdContacto.INSERTAR_CONTACTO(OBJ, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el contacto: " + ex.Message;
            }
        }

        // Método para actualizar
        public void Actualizar_Contacto(CE_Contacto OBJ,int idUsuario, out int resultado, out string mensaje)
        {
            OBJ.Id_Modificador = idUsuario;
            try
            {
                _cdContacto.ACTUALIZAR_CONTACTO(OBJ, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar  el contacto: " + ex.Message;
            }

        }

        // Método para listar
        public List<CE_Contacto> CN_Listar_Contacto(CE_Contacto OBJ, out int resultado, out string mensaje)
        {
            try
            {
                 return _cdContacto.LISTAR_CONTACTO(out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar los Contacto: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_Contacto> Filtrar_Contacto(CE_Contacto OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdContacto.FILTRAR_CONTACTO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar Contaco: " + EX.Message);
            }
        }
        public List<CE_Contacto> BUSCAR_CONTACTO_POR_ID(CE_Contacto obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdContacto.BUSCAR_CONTACTO_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al buscar el contacto por ID: " + ex.Message;
                return new List<CE_Contacto>();
            }
        }

    }
}
