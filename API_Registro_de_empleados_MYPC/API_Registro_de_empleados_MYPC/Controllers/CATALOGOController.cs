using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CATALOGOController : ControllerBase
    {
        private readonly CN_CATALOGO _cnCatalogo;
        CE_CATALOGO _CE_CATALOGO = new CE_CATALOGO();

        public CATALOGOController(IConfiguration configuration)
        {
            _cnCatalogo = new CN_CATALOGO(configuration);
        }

        // Listar catálogos
        [HttpGet("Listar_catalogo")]
        public ActionResult<List<CE_CATALOGO>> Listar_catalogo()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var resultado_lista = _cnCatalogo.LISTAR_CATALOGO(out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar catálogos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Filtrar por nombre
        [HttpGet("Filtrar_catalogo")]
        public ActionResult<List<CE_CATALOGO>> Filtrar_catalogo(string nombre)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_CATALOGO.Nombre = nombre;

            try
            {
                var resultado_lista = _cnCatalogo.FILTRAR_CATALOGO(_CE_CATALOGO, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar catálogos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPost("insertar_catalogo")]
        public ActionResult Insertar_catalogo([FromBody] AM_CATALOGO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

      

            try
            {
                // Recuperar Id del usuario autenticado
                var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
            
                 int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                CE_CATALOGO nuevoCatalogo = new CE_CATALOGO
                {
                    Id_Tipo_Catalogo = modelo.Id_Tipo_Catalogo,
                    Nombre = modelo.Nombre,
                    Activo = modelo.Activo,
                    Id_Creador = modelo.Id_Creador = idUsuario,
                    Id_Modificador = modelo.Id_Modificador = idUsuario,
                };
                _cnCatalogo.INSERTAR_CATALOGO(nuevoCatalogo, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado al insertar catálogo: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPut("actualizar_catalogo")]
        public ActionResult Actualizar_catalogo([FromBody] AM_CATALOGO modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

      

            try
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                CE_CATALOGO modificado = new CE_CATALOGO
                {
                    Id_Catalogo = modelo.Id_Catalogo,
                    Id_Tipo_Catalogo = modelo.Id_Tipo_Catalogo,
                    Nombre = modelo.Nombre,
                    Activo = modelo.Activo,
                    Id_Modificador = modelo.Id_Modificador = idUsuario,
                };
                _cnCatalogo.ACTUALIZAR_CATALOGO(modificado, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error inesperado al actualizar catálogo: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Buscar catálogo por ID
        [HttpGet("Buscar_catalogo_por_id")]
        public ActionResult<List<CE_CATALOGO>> Buscar_catalogo_por_id(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_CATALOGO filtro_por_ID = new CE_CATALOGO { Id_Catalogo = id };

            try
            {
                var resultado_filtro = _cnCatalogo.BUSCAR_CATALOGO_POR_ID(filtro_por_ID, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_filtro);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al buscar catálogo por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
    }
}