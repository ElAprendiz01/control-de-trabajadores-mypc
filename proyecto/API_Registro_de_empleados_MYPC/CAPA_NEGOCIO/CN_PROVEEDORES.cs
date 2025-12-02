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
    public class CN_PROVEEDORES
    {
        private readonly CD_PROVEEDORES _cdproveedores;

        public CN_PROVEEDORES(IConfiguration configuration)
        {
            _cdproveedores = new CD_PROVEEDORES(configuration);
        }
        // Insertar proveedor
        public void INSERTAR_PROVEEDOR(CE_PROVEEDORES obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdproveedores.INSERTAR_PROVEEDOR(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar proveedor: " + ex.Message;
            }
        }

        // Actualizar proveedor
        public void ACTUALIZAR_PROVEEDOR(CE_PROVEEDORES obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdproveedores.ACTUALIZAR_PROVEEDOR(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar proveedor: " + ex.Message;
            }
        }

        // Listar todos los proveedores
        public List<CE_PROVEEDORES> LISTAR_PROVEEDORES(out int resultado, out string mensaje)
        {
            try
            {
                return _cdproveedores.LISTAR_PROVEEDORES(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar proveedores: " + ex.Message);
            }
        }

        // Filtrar proveedor por RUC
        public List<CE_PROVEEDORES> FILTRAR_PROVEEDOR_POR_RUC(CE_PROVEEDORES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdproveedores.FILTRAR_PROVEEDOR_POR_RUC(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar proveedor por RUC: " + ex.Message);
            }
        }

        // Buscar proveedor por ID
        public List<CE_PROVEEDORES> BUSCAR_PROVEEDOR_POR_ID(CE_PROVEEDORES obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdproveedores.BUSCAR_PROVEEDOR_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar proveedor por ID: " + ex.Message);
            }
        }

    }
}
