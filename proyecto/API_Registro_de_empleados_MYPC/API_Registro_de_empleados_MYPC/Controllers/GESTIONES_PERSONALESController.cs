using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GESTIONES_PERSONALESController : ControllerBase
    {
        private readonly CN_GESTIONES_PERSONALES _cnGestion;
        CE_GESTIONES_PERSONALES _CE_GESTION = new CE_GESTIONES_PERSONALES();

        public GESTIONES_PERSONALESController(IConfiguration configuration)
        {
            _cnGestion = new CN_GESTIONES_PERSONALES(configuration);
        }

        // Listar gestiones personales
        [HttpGet("Listar_gestiones_personales")]
        public ActionResult<List<CE_GESTIONES_PERSONALES>> Listar_gestiones_personales()
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            try
            {
                var lista = _cnGestion.LISTAR_GESTION_PERSONAL(out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Filtrar gestiones personales por persona
        [HttpGet("Filtrar_gestiones_personales_por_persona")]
        public ActionResult<List<CE_GESTIONES_PERSONALES>> Filtrar(int idPersona)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            var filtro = new CE_GESTIONES_PERSONALES { Id_Persona = idPersona };

            try
            {
                var lista = _cnGestion.FILTRAR_GESTION_PERSONAL(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Buscar por ID
        [HttpGet("Buscar_gestion_por_id")]
        public ActionResult<List<CE_GESTIONES_PERSONALES>> BuscarPorId(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            var filtro = new CE_GESTIONES_PERSONALES { Id_Gestion = id };

            try
            {
                var lista = _cnGestion.BUSCAR_GESTION_POR_ID(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al buscar por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Insertar gestión personal
        [HttpPost("Insertar_gestion_personal")]
        public ActionResult Insertar([FromBody] AM_GESTIONES_PERSONALES modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var entidad = new CE_GESTIONES_PERSONALES
            {
                Id_Persona = modelo.Id_Persona,
                Fecha_Ingreso = modelo.Fecha_Ingreso,
                Dias_Vacaciones = modelo.Dias_Vacaciones,
                Permisos = modelo.Permisos,
                Id_Estado = modelo.Id_Estado
            };

            try
            {   //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                int idUsuario = 7; // temporal
                _cnGestion.INSERTAR_GESTION_PERSONAL(entidad, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al insertar: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Actualizar gestión personal
        [HttpPut("Actualizar_gestion_personal")]
        public ActionResult Actualizar([FromBody] AM_GESTIONES_PERSONALES modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var entidad = new CE_GESTIONES_PERSONALES
            {
                Id_Gestion = modelo.Id_Gestion,
                Id_Persona = modelo.Id_Persona,
                Fecha_Ingreso = modelo.Fecha_Ingreso,
                Dias_Vacaciones = modelo.Dias_Vacaciones,
                Permisos = modelo.Permisos,
                Id_Estado = modelo.Id_Estado
            };

            try
            {    //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                int idUsuario = 7; // temporal
                _cnGestion.ACTUALIZAR_GESTION_PERSONAL(entidad, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
    }
}

