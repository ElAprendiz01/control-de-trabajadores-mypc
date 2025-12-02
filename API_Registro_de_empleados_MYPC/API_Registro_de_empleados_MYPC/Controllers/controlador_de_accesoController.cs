using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Security;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class controlador_de_accesoController : ControllerBase
    {
        private readonly CN_USUARIOS _usuarios;
        private readonly Utilities _utils;

        public controlador_de_accesoController(CN_USUARIOS usuarios, Utilities utils)
        {
            _usuarios = usuarios;
            _utils = utils;
        }

        int resultado;
        string mensaje;

        [AllowAnonymous]
        [HttpPost("Registrarse")]
        public IActionResult Registrarse([FromBody] UsuarioDTO user)
        {
            var nuevoUsuario = new CE_USUARIOS
            {
                Id_Persona = user.Id_Persona,
                Usuario = user.Usuario,
                Contrasena = _utils.EncryptSHA256(user.Contrasena),
                Id_Rol = user.Id_rol,
                Id_Estado = user.Id_Estado,
                Id_Creador = user.Id_Creador,
                Id_Modificador = user.Id_Modificador
            };

            AM_Resultado _Resultado = new AM_Resultado();
            try
            {
                _usuarios.INSERTAR_USUARIO(nuevoUsuario, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;
                return Ok(new { resultado, mensaje });
            }
            catch
            {
                return BadRequest(_Resultado);
            }
        }
        [HttpPost("LOGIN")]
        public IActionResult Login([FromBody] UsuarioDTO login)
        {
            try
            {
                // Validar que se haya enviado la contraseña
                if (string.IsNullOrWhiteSpace(login.Contrasena))
                    return BadRequest(new { isSuccess = false, token = "", mensaje = "La contraseña es requerida." });

                // Obtener usuario desde la base de datos
                var usuario = _usuarios.CN_ObtenerUsuario(login.Usuario, out string mensaje, out int resultado);

                if (usuario == null)
                    return NotFound(new { isSuccess = false, token = "", mensaje = "Usuario no encontrado." });

                // Codificar la contraseña ingresada
                string passwordEncriptada = _utils.EncryptSHA256(login.Contrasena);

                // Comparar con la contraseña almacenada
                if (usuario.Contrasena != passwordEncriptada)
                    return Unauthorized(new { isSuccess = false, token = "", mensaje = "Contraseña incorrecta." });

                // Generar el token si todo es correcto
                string token = _utils.generarJWT(usuario);
                if (string.IsNullOrWhiteSpace(token))
                    return StatusCode(500, new { isSuccess = false, token = "", mensaje = "Error al generar el token." });

                // Todo correcto
                return Ok(new
                {
                    isSuccess = true,
                    tokenAccess = new { token = token },
                    usuario = new
                    {
                        nombre = usuario.Usuario,         
                        id = usuario.Id_Persona,          
                        rol = usuario.Rol ?? "sin rol"    
                    }
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, token = "", mensaje = $"Error interno: {ex.Message}" });
            }
        }

    }
}