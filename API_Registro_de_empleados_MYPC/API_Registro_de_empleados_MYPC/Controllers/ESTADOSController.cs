using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ESTADOSController : ControllerBase
    {
        private readonly CN_ESTADO _cnestado;
        CE_ESTADO _CE_ESTADO = new CE_ESTADO(); // Instancia de la entidad estado
       
        public ESTADOSController(IConfiguration configuration)
        {
            _cnestado = new CN_ESTADO(configuration); // Inicializa el objeto de negocio con la configuración
        }
        // listar 
        [HttpGet("Listar_estado")]
        public ActionResult <List<CE_ESTADO>> Listar_estado()
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();
            

            try
            {
                var resultado_lista = _cnestado.LISTAR_ESTADOS(out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar estados: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        // metodo para filtrar
        [HttpGet("Filtrar_estado")]
        public ActionResult<List<CE_ESTADO>> Filtrar_estado(string estado)
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_ESTADO.Estado = estado;

            try
            {
                var resultado_lista = _cnestado.FILTRAR_ESTADOS(_CE_ESTADO, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado); // SP devolvió error o no se encontró ningún resultado

                return Ok(resultado_lista); // Lista válida retornada
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error en servidor: " + ex.Message;
                return StatusCode(500, _Resultado); // Devuelve 500 con info útil
            }
        }
            // metodo para insetar un esatdo 
        [HttpPost("insertarEstados")]
        public ActionResult INSERATAR_ESTADO([FromBody] Apis_models.AM_ESTADOS _AM_ESATDO)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            // Crear entidad de estado
        

            try
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

               CE_ESTADO nuevoEstado = new CE_ESTADO
                {
                    Estado = _AM_ESATDO.Estado,
                    Activo = _AM_ESATDO.Activo,
                    Id_Creador =_AM_ESATDO.Id_Creador = idUsuario,
                   Id_Modificador = _AM_ESATDO.Id_Modificador = idUsuario
             

               };
           

                // Invocar capa de negocio con trazabilidad
                _cnestado.INSERTAR_ESTADO(nuevoEstado,  out resultado, out mensaje);
                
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
        // metodo de actualizar
        [HttpPut("actualizarEstados")]
        public ActionResult ACTUALIZAR_ESTADO([FromBody] AM_ESTADOS _AM_ESTADO)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

        

            try
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                CE_ESTADO estadoModificado = new CE_ESTADO
                {
                    Id_Estado = _AM_ESTADO.Id_Estado,
                    Estado = _AM_ESTADO.Estado,
                    Activo = _AM_ESTADO.Activo,
                    Id_Modificador = _AM_ESTADO.Id_Modificador= idUsuario
                };
                _cnestado.ACTUALIZAR_ESTADO(estadoModificado, idUsuario, out resultado, out mensaje);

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
        // metodo para buscar estado por id

        [HttpGet("Buscar_estado_por_id")]
        public ActionResult<List<CE_ESTADO>> BuscarEstadoPorId(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_ESTADO estadoFiltro = new CE_ESTADO { Id_Estado = id };

            try
            {
                var resultado_filtro = _cnestado.BUSCAR_ESTADO_POR_ID(estadoFiltro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_filtro);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar estado por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

    }
}
