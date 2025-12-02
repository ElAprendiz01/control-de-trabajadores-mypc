using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TIPO_CATALOGOController : ControllerBase
    {
        private readonly CN_TIPO_CATALOGO _cntipoCatalogo;
        private CE_TIPO_CATALOGO _CE_TIPO_CATALOGO = new CE_TIPO_CATALOGO();

        public TIPO_CATALOGOController(IConfiguration configuration)
        {
            _cntipoCatalogo = new CN_TIPO_CATALOGO(configuration);
        }

        // Listar tipo catálogo
        [HttpGet("Listar_tipo_catalogo")]
        public ActionResult <List<CE_TIPO_CATALOGO>> Listar_tipo_catalogo()
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var resultado_lista = _cntipoCatalogo.LISTAR_TIPO_CATALOGO(out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar tipos de catálogo: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Filtrar tipo catálogo
        [HttpGet("Filtrar_tipo_catalogo")]
        public ActionResult<List<CE_TIPO_CATALOGO>> Filtrar_tipo_catalogo(string nombre)
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_TIPO_CATALOGO.Nombre = nombre;

            try
            {
                var resultado_lista = _cntipoCatalogo.FILTRAR_TIPO_CATALOGO(_CE_TIPO_CATALOGO, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar tipos de catálogo: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPost("insertar_tipo_catalogo")]
        public ActionResult Insertar_tipo_catalogo([FromBody] AM_TIPO_CATALOGO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            CE_TIPO_CATALOGO nuevoTipo = new CE_TIPO_CATALOGO
            {
                Nombre = modelo.Nombre,
                Activo = modelo.Activo
            };

            try
            {
                // Recuperar Id del usuario autenticado
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                                   // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cntipoCatalogo.INSERTAR_TIPO_CATALOGO(nuevoTipo, idUsuario, out resultado, out mensaje);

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

        [HttpPut("actualizar_tipo_catalogo")]
        public ActionResult Actualizar_tipo_catalogo([FromBody] AM_TIPO_CATALOGO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            CE_TIPO_CATALOGO modificado = new CE_TIPO_CATALOGO
            {
                Id_Tipo_Catalogo = modelo.Id_Tipo_Catalogo,
                Nombre = modelo.Nombre,
                Activo = modelo.Activo
            };

            try
            {
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                                   // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cntipoCatalogo.ACTUALIZAR_TIPO_CATALOGO(modificado, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado al actualizar: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        // Buscar tipo catálogo por ID
        [HttpGet("Buscar_tipo_catalogo_por_id")]
        public ActionResult<List<CE_TIPO_CATALOGO>> Buscar_tipo_catalogo_por_id(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_TIPO_CATALOGO _ID_TIPO_CATALOGO = new CE_TIPO_CATALOGO { Id_Tipo_Catalogo = id };

            try
            {
                var resultado_filtro = _cntipoCatalogo.FILTRAR_TIPO_CATALOGO_POR_ID(_ID_TIPO_CATALOGO, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_filtro);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar tipo catálogo por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
    }
}