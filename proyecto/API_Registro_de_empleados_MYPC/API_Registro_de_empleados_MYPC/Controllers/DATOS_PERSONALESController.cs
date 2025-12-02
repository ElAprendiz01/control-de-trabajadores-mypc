using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DATOS_PERSONALESController : ControllerBase
    {
        private readonly CN_DATOS_PERSONALES _cnDatos;
        CE_DATOS_PERSONALES _CE_DATOS = new CE_DATOS_PERSONALES();

        public DATOS_PERSONALESController(IConfiguration configuration)
        {
            _cnDatos = new CN_DATOS_PERSONALES(configuration);
        }

        [HttpGet("Listar_datos_personales")]
        public ActionResult<List<CE_DATOS_PERSONALES>> Listar_datos_personales()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var resultado_lista = _cnDatos.LISTAR_DATOS_PERSONALES(out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar datos personales: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Filtrar_datos_personales")]
        public ActionResult<List<CE_DATOS_PERSONALES>> Filtrar(string nombre)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_DATOS.Primer_Nombre = nombre;

            try
            {
                var resultado_lista = _cnDatos.FILTRAR_DATOS_PERSONALES(_CE_DATOS, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar datos personales: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        [HttpGet("Buscar_datos_personales_por_id")]
        public ActionResult<List<CE_DATOS_PERSONALES>> Buscar_por_id(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_DATOS_PERSONALES filtro = new CE_DATOS_PERSONALES { Id_Persona = id };

            try
            {
                var resultado_filtro = _cnDatos.BUSCAR_DATOS_PERSONALES_POR_ID(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_filtro);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al buscar datos personales por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        [HttpPost("insertar_datos_personales")]
        public ActionResult Insertar_datos_personales([FromBody] AM_DATOS_PERSONALES modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            CE_DATOS_PERSONALES nuevo = new CE_DATOS_PERSONALES
            {
                Genero = modelo.Genero,
                Primer_Nombre = modelo.Primer_Nombre,
                Segundo_Nombre = modelo.Segundo_Nombre,
                Primer_Apellido = modelo.Primer_Apellido,
                Segundo_Apellido = modelo.Segundo_Apellido,
                Fecha_Nacimiento = modelo.Fecha_Nacimiento,
                Tipo_DNI = modelo.Tipo_DNI,
                DNI = modelo.DNI,
                Id_Estado = modelo.Id_Estado
            };

            try
            {
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                                   // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnDatos.INSERTAR_DATOS_PERSONALES(nuevo, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado al insertar los datos personales: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPut("actualizar_datos_personales")]
        public ActionResult Actualizar_datos_personales([FromBody] AM_DATOS_PERSONALES modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            CE_DATOS_PERSONALES actualizado = new CE_DATOS_PERSONALES
            {
                Id_Persona = modelo.Id_Persona,
                Genero = modelo.Genero,
                Primer_Nombre = modelo.Primer_Nombre,
                Segundo_Nombre = modelo.Segundo_Nombre,
                Primer_Apellido = modelo.Primer_Apellido,
                Segundo_Apellido = modelo.Segundo_Apellido,
                Fecha_Nacimiento = modelo.Fecha_Nacimiento,
                Tipo_DNI = modelo.Tipo_DNI,
                DNI = modelo.DNI,
                Id_Estado = modelo.Id_Estado
            };

            try
            {
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                                   // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnDatos.ACTUALIZAR_DATOS_PERSONALES(actualizado, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado al actualizar los datos personales: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
    }
}
