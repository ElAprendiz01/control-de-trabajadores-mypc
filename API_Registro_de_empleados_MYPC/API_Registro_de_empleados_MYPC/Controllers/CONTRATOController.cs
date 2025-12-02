using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;
using Microsoft.AspNetCore.Authorization;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CONTRATOController : ControllerBase
    {
        private readonly CN_CONTRATO _cnContrato;
        

        public CONTRATOController(IConfiguration configuration)
        {
            _cnContrato = new CN_CONTRATO(configuration);
        }
        // buscar por id persona
        [HttpGet("Buscar_contrato_por_id_persona")]
        public ActionResult<List<CE_CONTRATO>> Buscar_por_id_persona(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_CONTRATO filtro = new CE_CONTRATO { Id_Persona = id };

            try
            {
                var lista = _cnContrato.FILTRAR_POR_ID_persona(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar contrato por ID_PERSONA: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }


        // Listar contratos
       
        [HttpGet("Listar_contratos")]
        public ActionResult<List<CE_CONTRATO>> Listar_contratos()
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var filtro = new CE_CONTRATO { Id_Contrato = 1 }; // requerido por el SP en acción 4

            try
            {
                var lista = _cnContrato.LISTAR_CONTRATO( out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar contratos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Buscar_contrato_por_id")]
        public ActionResult<List<CE_CONTRATO>> BuscarContratoPorId(int id)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var filtro = new CE_CONTRATO { Id_Contrato = id };

            try
            {
                var lista = _cnContrato.FILTRAR_CONTRATO(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar contrato por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Insertar contrato
        [HttpPost("Insertar_contrato")]
        public ActionResult Insertar_contrato([FromBody] AM_CONTRATO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

         

            try
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                var contrato = new CE_CONTRATO
                {
                    Id_Persona = modelo.Id_Persona,
                    Id_Puesto = modelo.Id_Puesto,
                    Tipo_Contrato = modelo.Tipo_Contrato,
                    Fecha_Inicio = modelo.Fecha_Inicio,
                    Fecha_Fin = modelo.Fecha_Fin,
                    Id_Estado = modelo.Id_Estado,
                    Id_Creador = modelo.Id_Creador = idUsuario,
                    Id_Modificador = modelo.Id_Modificador = idUsuario
                };
                _cnContrato.INSERTAR_CONTRATO(contrato,  out resultado, out mensaje);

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
        // Actualizar contrato
        [HttpPut("Actualizar_contrato")]
        public ActionResult Actualizar_contrato([FromBody] AM_CONTRATO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

          

            try
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                var contrato = new CE_CONTRATO
                {
                    Id_Contrato = modelo.Id_Contrato,
                    Id_Persona = modelo.Id_Persona,
                    Id_Puesto = modelo.Id_Puesto,
                    Tipo_Contrato = modelo.Tipo_Contrato,
                    Fecha_Inicio = modelo.Fecha_Inicio,
                    Fecha_Fin = modelo.Fecha_Fin,
                    Id_Estado = modelo.Id_Estado,
                    Id_Modificador = modelo.Id_Modificador = idUsuario
                };
                _cnContrato.ACTUALIZAR_CONTRATO(contrato, out resultado, out mensaje);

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