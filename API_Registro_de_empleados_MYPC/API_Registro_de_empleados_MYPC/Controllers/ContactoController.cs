using API_Registro_de_empleados_MYPC.Apis_models;
using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactoController : ControllerBase
    {
        private readonly CN_Contacto _cnContacto;
        CE_Contacto _CE_Contacto = new CE_Contacto();

        public ContactoController(IConfiguration configuration)
        {
            _cnContacto = new CN_Contacto(configuration);
        }
        [HttpGet("Listar_contacto")]
        public ActionResult <List<CE_Contacto>> Listar_contacto()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var resultado_lista = _cnContacto.CN_Listar_Contacto(_CE_Contacto, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar contactos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Filtrar_contacto")]
        public ActionResult <List<CE_Contacto>>  Filtrar_contacto(int id_persona)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_Contacto filtro = new CE_Contacto { Id_Persona = id_persona };

            try
            {
                var resultado_lista = _cnContacto.Filtrar_Contacto(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar contactos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Buscar_contacto_por_id")]
        public ActionResult <List<CE_Contacto>>  Buscar_contacto_por_id(int id_contacto)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_Contacto filtro = new CE_Contacto { Id_Contacto = id_contacto };

            try
            {
                var resultado_lista = _cnContacto.BUSCAR_CONTACTO_POR_ID(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al buscar contacto por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPost("Insertar_Contacto")]
        public ActionResult Insertar_Contacto([FromBody] AM_Contacto modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
            
                _CE_Contacto.Id_Persona = modelo.Id_Persona;
                _CE_Contacto.Tipo_Contacto = modelo.Tipo_Contacto;
                _CE_Contacto.Contacto = modelo.Contacto;
                _CE_Contacto.Id_Estado = modelo.Id_Estado;
                _CE_Contacto.Id_Creador = modelo.Id_Creador = idUsuario;
                _CE_Contacto.Id_Modificador = modelo.Id_Modificador = idUsuario;

                _cnContacto.INSERTAR_CONTACTO(_CE_Contacto,  out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al insertar contacto: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPut("Actualizar_Contacto")]
        public ActionResult Actualizar_Contacto([FromBody] AM_Contacto modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

         
            try
            {   var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                _CE_Contacto.Id_Contacto = modelo.Id_Contacto;
                _CE_Contacto.Id_Persona = modelo.Id_Persona;
                _CE_Contacto.Tipo_Contacto = modelo.Tipo_Contacto;
                _CE_Contacto.Contacto = modelo.Contacto;
                _CE_Contacto.Id_Estado = modelo.Id_Estado;
                _CE_Contacto.Id_Modificador = modelo.Id_Modificador = idUsuario;

                _cnContacto.Actualizar_Contacto(_CE_Contacto,  out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar contacto: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
    }
}
