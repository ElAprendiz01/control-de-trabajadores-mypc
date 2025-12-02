using API_Registro_de_empleados_MYPC.Apis_models;
using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ENTREGaACTIVOController : ControllerBase
    {
        private readonly CN_ENTREGA_ACTIVOS _cnEntregaActivo;
        CE_ENTREGA_ACTIVO _ceEntregaActivo = new CE_ENTREGA_ACTIVO();
        
        public ENTREGaACTIVOController(IConfiguration configuration)
        {
            _cnEntregaActivo = new CN_ENTREGA_ACTIVOS( configuration);
        }

        [HttpGet("Listar_entregas")]
        public ActionResult<List<CE_ENTREGA_ACTIVO>> Listar_entregas()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var lista = _cnEntregaActivo.LISTAR_ENTREGAS(out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar entregas: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Filtrar_entregas")]
        public ActionResult<List<CE_ENTREGA_ACTIVO>> Filtrar_entregas(DateTime fechaEntrega)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            _ceEntregaActivo.Fecha_Entrega = fechaEntrega;

            try
            {
                var lista = _cnEntregaActivo.FILTRAR_ENTREGAS(_ceEntregaActivo, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar entregas: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPost("Insertar_entrega")]
        public ActionResult Insertar_entrega([FromBody] AM_ENTREGA_ACTIVO _AM_ENTREGA)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            // Crear entidad de entrega
            CE_ENTREGA_ACTIVO nuevaEntrega = new CE_ENTREGA_ACTIVO
            {
                Observaciones = _AM_ENTREGA.Observaciones,
                Fecha_Entrega = _AM_ENTREGA.Fecha_Entrega,
                Id_Estado = _AM_ENTREGA.Id_Estado
            };

            try
            {
                // Recuperar Id del usuario autenticado
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                                   // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                // Invocar capa de negocio con trazabilidad
                _cnEntregaActivo.INSERTAR_ENTREGA(nuevaEntrega, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0
                    ? Ok(_Resultado)
                    : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        [HttpPut("actualizar_entrega")]
        public ActionResult Actualizar_entrega([FromBody] AM_ENTREGA_ACTIVO _AM_ENTREGA)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            // Crear entidad de entrega con los datos a modificar
            CE_ENTREGA_ACTIVO entregaModificada = new CE_ENTREGA_ACTIVO
            {
                Id_Entrega = _AM_ENTREGA.Id_Entrega,
                Observaciones = _AM_ENTREGA.Observaciones,
                Id_Estado = _AM_ENTREGA.Id_Estado
            };

            try
            {
                // Recuperar Id del usuario autenticado
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                 // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                // Invocar capa de negocio con trazabilidad
                _cnEntregaActivo.ACTUALIZAR_ENTREGA(entregaModificada, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0
                    ? Ok(_Resultado)
                    : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        [HttpGet("Buscar_entrega_por_id")]
        public ActionResult<List<CE_ENTREGA_ACTIVO>> BuscarEntregaPorId(int ID_ENTREGA_ACTIVO)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_ENTREGA_ACTIVO entregaFiltro = new CE_ENTREGA_ACTIVO { Id_Entrega = ID_ENTREGA_ACTIVO };

            try
            {
                var resultado_filtro = _cnEntregaActivo.BUSCAR_ENTREGA_POR_ID(entregaFiltro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_filtro);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar entrega por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

    }
}
