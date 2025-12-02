using API_Registro_de_empleados_MYPC.Apis_models;
using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DireccionController : ControllerBase
    {
        private readonly CN_Direccion _cnDireccion;
        CE_Direccion _CE_Direccion = new CE_Direccion();

        public DireccionController(IConfiguration configuration)
        {
            _cnDireccion = new CN_Direccion(configuration);
        }

        [HttpGet("Listar_Direccion")]
        public ActionResult <List<CE_Direccion>> Listar_Direccion()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var lista = _cnDireccion.LISTAR_DIRECCION(out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar direcciones: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Filtrar_Direccion")]
        public ActionResult<List<CE_Direccion>> Filtrar_Direccion(int id_persona)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_Direccion.Id_Persona = id_persona;

            try
            {
                var lista = _cnDireccion.FILTRAR_DIRECCION(_CE_Direccion, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar direcciones: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Buscar_Direccion_por_id")]
        public ActionResult<List<CE_Direccion>> Buscar_Direccion_por_id(int id_direccion)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_Direccion.Id_Direccion = id_direccion;

            try
            {
                var lista = _cnDireccion.BUSCAR_DIRECCION_POR_ID(_CE_Direccion, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al buscar dirección por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPost("Insertar_Direccion")]
        public ActionResult Insertar_Direccion([FromBody] AM_Direccion modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            _CE_Direccion.Id_Persona = modelo.Id_Persona;
            _CE_Direccion.Calle = modelo.Calle;
            _CE_Direccion.Ciudad = modelo.Ciudad;
            _CE_Direccion.Codigo_Postal = modelo.Codigo_Postal;
            _CE_Direccion.Id_Estado = modelo.Id_Estado;

            try
            {
                // Recuperar Id del usuario autenticado
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                _cnDireccion.INSERTAR_DIRECCION(_CE_Direccion, idUsuario, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al insertar dirección: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPut("Actualizar_Direccion")]
        public ActionResult Actualizar_Direccion([FromBody] AM_Direccion modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            _CE_Direccion.Id_Direccion = modelo.Id_Direccion;
            _CE_Direccion.Id_Persona = modelo.Id_Persona;
            _CE_Direccion.Calle = modelo.Calle;
            _CE_Direccion.Ciudad = modelo.Ciudad;
            _CE_Direccion.Codigo_Postal = modelo.Codigo_Postal;
            _CE_Direccion.Id_Estado = modelo.Id_Estado;
            _CE_Direccion.Id_Modificador = modelo.Id_Modificador;

            try
            {
                // Recuperar Id del usuario autenticado
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                _cnDireccion.ACTUALIZAR_DIRECCION(_CE_Direccion,idUsuario , out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar dirección: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

    }
}
