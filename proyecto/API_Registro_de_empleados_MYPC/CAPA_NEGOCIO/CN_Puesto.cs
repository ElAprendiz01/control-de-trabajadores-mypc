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
    public class CN_Puesto
    {
        private readonly CD_Puesto _cdPuesto;

        public CN_Puesto(IConfiguration configuration)
        {
            _cdPuesto = new CD_Puesto(configuration);
        }

        // Método para insertar
        public void Insertar_Puesto(CE_Puesto OBJ,int idUsuario, out int resultado, out string mensaje )
        {
            OBJ.Id_Creador = idUsuario;
            OBJ.Id_Modificador = idUsuario;
            try
            {
                _cdPuesto.Insertar_Puesto(OBJ,out resultado, out mensaje );
            }
            catch (Exception EX)
            {
                throw new Exception("Error al insertar Puesto: " + EX.Message);
            }
        }

        // Método para actualizar
        public void Actualizar_Puesto(CE_Puesto OBJ, int idUsuario, out int resultado, out string mensaje )
        {
            OBJ.Id_Modificador = idUsuario;
            try
            {
                _cdPuesto.Actualizar_Puesto(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al Actualizar Puesto: " + EX.Message);
            }

        }

        // Método para listar
        public List<CE_Puesto> CN_Listar_Puesto( out int resultado, out string mensaje)
        {
            try
            {
                return _cdPuesto.LISTAR_PUESTO(out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar Puesto: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_Puesto> Filtrar_Puesto(CE_Puesto OBJ , out int resultado, out string mensaje)
        {
            try
            {
                return _cdPuesto.FILTRAR_PUESTO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar Puesto: " + EX.Message);
            }
        }
        public List<CE_Puesto> BUSCAR_PUESTO_POR_ID(CE_Puesto obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdPuesto.Buscar_Puesto_Por_Id(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar el PUESTO por ID: " + ex.Message);
            }
        }
    }
}
