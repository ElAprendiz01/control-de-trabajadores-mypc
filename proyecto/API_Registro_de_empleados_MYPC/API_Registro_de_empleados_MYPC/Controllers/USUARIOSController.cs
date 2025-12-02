/*using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class USUARIOSController : ControllerBase
    {
        private readonly CN_USUARIOS _cnUsuario;
        CE_USUARIOS _CE_USUARIO = new CE_USUARIOS();

        public USUARIOSController(IConfiguration configuration)
        {
            _cnUsuario = new CN_USUARIOS(configuration);
        }

        // Listar usuarios
        [HttpGet("Listar_usuarios")]
        public ActionResult Listar_usuarios()
        {
            try
            {
                var resultado = _cnUsuario.LISTAR_USUARIO();
                if (resultado == null || resultado.Count == 0)
                    return NoContent();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Filtrar usuarios por nombre
        [HttpGet("Filtrar_usuarios")]
        public ActionResult<List<CE_USUARIOS>> Filtrar_usuarios(string nombre)
        {
            _CE_USUARIO.Usuario = nombre;
            try
            {
                var resultado = _cnUsuario.FILTRAR_USUARIO(_CE_USUARIO);
                if (resultado == null || resultado.Count == 0)
                    return NoContent();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al filtrar usuarios: " + ex.Message);
                return StatusCode(500, new { mensaje = "Error al filtrar usuarios." });
            }
        }

        // Insertar usuario
        [HttpPost("Insertar_usuario")]
        public ActionResult Insertar_usuario([FromBody] Apis_models.AM_USUARIOS _AM_USUARIO)
        {
            _CE_USUARIO.Usuario = _AM_USUARIO.Usuario;
            _CE_USUARIO.Contrasena = _AM_USUARIO.Contrasena;
            _CE_USUARIO.Id_Persona = _AM_USUARIO.Id_Persona;
            _CE_USUARIO.Id_Rol = _AM_USUARIO.Id_Rol;
            _CE_USUARIO.Id_Creador = _AM_USUARIO.Id_Creador;
            _CE_USUARIO.Id_Modificador = _AM_USUARIO.Id_Modificador;
            _CE_USUARIO.Id_Estado = _AM_USUARIO.Id_Estado;

            try
            {
                _cnUsuario.INSERTAR_USUARIO(_CE_USUARIO);
                return Ok("Usuario insertado correctamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al insertar el usuario.");
            }
        }

        // Actualizar usuario
        [HttpPut("Actualizar_usuario")]
        public ActionResult Actualizar_usuario([FromBody] Apis_models.AM_USUARIOS _AM_USUARIO)
        {
            _CE_USUARIO.Id_Usuario = _AM_USUARIO.Id_Usuario;
            _CE_USUARIO.Usuario = _AM_USUARIO.Usuario;
            _CE_USUARIO.Contrasena = _AM_USUARIO.Contrasena;
            _CE_USUARIO.Id_Persona = _AM_USUARIO.Id_Persona;
            _CE_USUARIO.Id_Rol = _AM_USUARIO.Id_Rol;
            _CE_USUARIO.Id_Modificador = _AM_USUARIO.Id_Modificador;
            _CE_USUARIO.Id_Estado = _AM_USUARIO.Id_Estado;

            try
            {
                _cnUsuario.ACTUALIZAR_USUARIO(_CE_USUARIO);
                return Ok("Usuario actualizado correctamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al actualizar el usuario.");
            }
        }
    }
}*/