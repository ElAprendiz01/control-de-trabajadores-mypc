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
    public class CN_PRODUCTO
    {
        private readonly CD_PRODUCTO _cdProducto;

        public CN_PRODUCTO(IConfiguration configuration)
        {
            _cdProducto = new CD_PRODUCTO(configuration);
        }

        // Método para insertar producto e inventario
        public void INSERTAR_PRODUCTO(CE_PRODUCTO obj, int Cantidad_Inicial,  DateTime fecha_vence, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdProducto.INSERTAR_PRODUCTO(obj, Cantidad_Inicial, fecha_vence, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar el producto: " + ex.Message;
            }
        }

        // Método para actualizar producto
        public void ACTUALIZAR_PRODUCTO(CE_PRODUCTO obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdProducto.ACTUALIZAR_PRODUCTO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar el producto: " + ex.Message;
            }
        }

        // Método para listar todos
        public List<CE_PRODUCTO> LISTAR_PRODUCTOS(out int resultado, out string mensaje)
        {
            try
            {
                return _cdProducto.LISTAR_PRODUCTOS(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar productos: " + ex.Message);
            }
        }

        // Método para filtrar por proveedor
        public List<CE_PRODUCTO> FILTRAR_PRODUCTO_POR_PROVEEDOR(CE_PRODUCTO obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdProducto.FILTRAR_PRODUCTO_POR_PROVEEDOR(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar producto por proveedor: " + ex.Message);
            }
        }

        // Método para buscar por ID
        public List<CE_PRODUCTO> BUSCAR_PRODUCTO_POR_ID(CE_PRODUCTO obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdProducto.BUSCAR_PRODUCTO_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar producto por ID: " + ex.Message);
            }
        }

    }
}
