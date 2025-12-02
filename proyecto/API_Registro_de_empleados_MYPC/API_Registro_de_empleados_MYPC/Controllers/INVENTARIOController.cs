using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class INVENTARIOController : ControllerBase
    {
        private readonly CN_INVENTARIO _cninventario;
        CE_INVENTARIO _ceinventario = new CE_INVENTARIO(); // Instancia de la entidad estado

        public INVENTARIOController(IConfiguration configuration)
        {
            _cninventario = new CN_INVENTARIO(configuration); // Inicializa el objeto de negocio con la configuración
        }
        [HttpGet("Listar_inventario")]
        public ActionResult<List<CE_INVENTARIO>> Listar_inventario()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var lista = _cninventario.LISTAR_INVENTARIOS(out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar inventarios: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Filtrar_inventario_con_ID_producto")]
        public ActionResult<List<CE_INVENTARIO>> Filtrar_inventario(int ID_Producto)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            _ceinventario.Id_Producto = ID_Producto;

            try
            {
                var lista = _cninventario.FILTRAR_INVENTARIOS(_ceinventario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar inventarios: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Buscar_inventario_por_id")]
        public ActionResult<List<CE_INVENTARIO>> Buscar_inventario_por_id(int id_inventario)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            var filtro = new CE_INVENTARIO { Id_Inventario = id_inventario };

            try
            {
                var lista = _cninventario.BUSCAR_INVENTARIO_POR_ID(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al buscar inventario por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }



    }
}
