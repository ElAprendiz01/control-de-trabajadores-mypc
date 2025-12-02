using API_Registro_de_empleados_MYPC.Apis_models;
using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PRODUCTOController : ControllerBase
    {
        private readonly CN_PRODUCTO _cnProducto;
        CE_PRODUCTO _CE_PRODUCTO = new CE_PRODUCTO();

        public PRODUCTOController(IConfiguration configuration)
        {
            _cnProducto = new CN_PRODUCTO(configuration);
        }

        // Listar productos
        [HttpGet("Listar_productos")]
        public ActionResult<List<CE_PRODUCTO>> Listar_productos()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var lista = _cnProducto.LISTAR_PRODUCTOS(out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar productos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Filtrar productos por proveedor
        [HttpGet("Filtrar_productos_por_proveedor")]
        public ActionResult<List<CE_PRODUCTO>> Filtrar_por_proveedor(int idProveedor)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            var filtro = new CE_PRODUCTO { Id_Proveedor = idProveedor };

            try
            {
                var lista = _cnProducto.FILTRAR_PRODUCTO_POR_PROVEEDOR(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar productos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        //  Buscar producto por ID
        [HttpGet("Buscar_producto_por_id")]
        public ActionResult<List<CE_PRODUCTO>> Buscar_producto_por_id(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            var filtro = new CE_PRODUCTO { Id_Producto = id };

            try
            {
                var lista = _cnProducto.BUSCAR_PRODUCTO_POR_ID(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar producto por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPost("Insertar_producto")]
        public ActionResult Insertar_producto([FromBody] AM_PRODUCTO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var entidad = new CE_PRODUCTO
            {
                Id_Proveedor = modelo.Id_Proveedor,
                Detalle = modelo.Detalle,
                Codigo_Producto = modelo.Codigo_Producto,
                Id_Marca = modelo.Id_Marca,
                Id_Tipo_Producto = modelo.Id_Tipo_Producto,
                Fecha_Ingreso = modelo.Fecha_Ingreso,
                Id_Estado = modelo.Id_Estado
            };

            try
            {
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnProducto.INSERTAR_PRODUCTO(entidad, modelo.Cantidad_Inicial ?? 0, modelo.fecha_vence ?? DateTime.MinValue , idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al insertar producto: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        [HttpPut("Actualizar_producto")]
        public ActionResult Actualizar_producto([FromBody] AM_PRODUCTO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var entidad = new CE_PRODUCTO
            {
                Id_Producto = modelo.Id_Producto,
                Id_Proveedor = modelo.Id_Proveedor,
                Detalle = modelo.Detalle,
                Codigo_Producto = modelo.Codigo_Producto,
                Id_Marca = modelo.Id_Marca,
                Id_Tipo_Producto = modelo.Id_Tipo_Producto,
                Id_Estado = modelo.Id_Estado
            };

            try
            {
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                                   //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnProducto.ACTUALIZAR_PRODUCTO(entidad, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar producto: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

    }
}
