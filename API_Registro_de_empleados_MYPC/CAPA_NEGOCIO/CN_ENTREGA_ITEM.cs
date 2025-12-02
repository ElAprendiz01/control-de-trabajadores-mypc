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
    public class CN_ENTREGA_ITEM
    {
        private readonly CD_ENTREGA_ITEM _CD_ENTREGA_ITEM;

        public CN_ENTREGA_ITEM(IConfiguration configuration)
        {
            _CD_ENTREGA_ITEM = new CD_ENTREGA_ITEM(configuration);
        }
        // Método para insertar con trazabilidad
        public void INSERTAR_ITEM(CE_ENTREGA_ITEM obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Asignar valores de auditoría
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _CD_ENTREGA_ITEM.INSERTAR_ITEM(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el ítem: " + ex.Message;
            }
        }

        // Método para listar ítems por Id_Entrega
        public List<CE_ENTREGA_ITEM> LISTAR_ITEMS(CE_ENTREGA_ITEM obj, out int resultado, out string mensaje)
        {
            try
            {
                return _CD_ENTREGA_ITEM.LISTAR_ITEMS(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar ítems: " + ex.Message);
            }
        }

        // Método para consultar ítem por Id_Item
        public List<CE_ENTREGA_ITEM> BUSCAR_ITEM_POR_ID(CE_ENTREGA_ITEM obj, out int resultado, out string mensaje)
        {
            try
            {
                return _CD_ENTREGA_ITEM.BUSCAR_ITEM_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar ítem por ID: " + ex.Message);
            }
        }

    }
}
