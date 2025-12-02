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
    public class CN_INVENTARIO
    {
        private readonly CD_INVENTARIO _cdInventario;

        public CN_INVENTARIO(IConfiguration configuration)
        {
            _cdInventario = new CD_INVENTARIO(configuration);
        }

        public List<CE_INVENTARIO> LISTAR_INVENTARIOS(out int resultado, out string mensaje)
        {
            try
            {
                return _cdInventario.LISTAR_INVENTARIO(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar inventarios: " + ex.Message);
            }
        }

        public List<CE_INVENTARIO> FILTRAR_INVENTARIOS(CE_INVENTARIO obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdInventario.FILTRAR_INVENTARIO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar inventarios: " + ex.Message);
            }
        }

        public List<CE_INVENTARIO> BUSCAR_INVENTARIO_POR_ID(CE_INVENTARIO obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdInventario.BUSCAR_INVENTARIO_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar inventario por ID: " + ex.Message);
            }
        }


    }
}
