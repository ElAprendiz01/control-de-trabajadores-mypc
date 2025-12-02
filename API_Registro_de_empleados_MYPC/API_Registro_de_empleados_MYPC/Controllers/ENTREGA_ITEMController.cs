using API_Registro_de_empleados_MYPC.Apis_models;
using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ENTREGA_ITEMController : ControllerBase
    {
        private readonly CN_ENTREGA_ITEM cN_ENTREGA_ITEM;
        CE_ENTREGA_ITEM _CE_ENTREGA_ITEM = new CE_ENTREGA_ITEM(); // Instancia de la entidad entrega_item
        public ENTREGA_ITEMController(IConfiguration configuration)
        {
            cN_ENTREGA_ITEM = new CN_ENTREGA_ITEM(configuration); // Inicializa el objeto de negocio con la configuración
        }
        [HttpGet("Listar_items")]
        public ActionResult<List<CE_ENTREGA_ITEM>> Listar_items(int idEntrega)
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();


            try
            {
                var resultado_lista = cN_ENTREGA_ITEM.LISTAR_ITEMS(_CE_ENTREGA_ITEM, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar ítems: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Buscar_item_por_id")]
        public ActionResult<List<CE_ENTREGA_ITEM>> BuscarItemPorId(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_ENTREGA_ITEM filtro = new CE_ENTREGA_ITEM { Id_Item = id };

            try
            {
                var resultado_lista = cN_ENTREGA_ITEM.BUSCAR_ITEM_POR_ID(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar ítem por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        [HttpPost("insertar_item")]
        public ActionResult InsertarItem([FromBody] AM_ENTREGA_ITEM _AM_ITEM)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            // Crear entidad desde el modelo
            CE_ENTREGA_ITEM nuevoItem = new CE_ENTREGA_ITEM
            {
                Id_Entrega = _AM_ITEM.Id_Entrega,
                Id_Inventario = _AM_ITEM.Id_Inventario,
                Cantidad = _AM_ITEM.Cantidad
            };

            try
            {
                // Recuperar Id del usuario autenticado
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                // Ejecutar inserción con trazabilidad
                cN_ENTREGA_ITEM.INSERTAR_ITEM(nuevoItem, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }



    }
}
