using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class USUARIOSController : ControllerBase
    {
        private readonly CN_USUARIOS _cnusuario;
        CE_USUARIOS _CE_USUARIO = new CE_USUARIOS();

        public USUARIOSController(IConfiguration configuration)
        {
            _cnusuario = new CN_USUARIOS(configuration);
        }

        // método para insertar un usuario
        [HttpPost("Insertar_Usuario")]
        public ActionResult InsertarUsuario([FromBody] AM_USUARIOS _AM_USUARIO)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            // Crear entidad CE_USUARIOS con los datos recibidos
            CE_USUARIOS nuevoUsuario = new CE_USUARIOS
            {
                Usuario = _AM_USUARIO.Usuario,
                Contrasena = _AM_USUARIO.Contrasena,
                Id_Persona = _AM_USUARIO.Id_Persona,
                Id_Rol = _AM_USUARIO.Id_Rol,
                Id_Creador = _AM_USUARIO.Id_Creador, // Asignar Id_Creador
                Id_Modificador = _AM_USUARIO.Id_Modificador, // Asignar Id_Modificador
                Id_Estado = _AM_USUARIO.Id_Estado
            };

            try
            {
                // Recuperar Id del usuario autenticado
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
               // int idUsuario = 7; // prueba temporal manual
                                   // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                // Invocar capa de negocio con trazabilidad
                _cnusuario.INSERTAR_USUARIO(nuevoUsuario,  out resultado, out mensaje);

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
        // método para actualizar un usuario
        [HttpPut("Actualizar_Usuario")]
        public ActionResult ActualizarUsuario([FromBody] AM_USUARIOS _AM_USUARIO)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            // Crear entidad CE_USUARIOS con los datos recibidos
            CE_USUARIOS usuarioModificado = new CE_USUARIOS
            {
                Id_Usuario = _AM_USUARIO.Id_Usuario,
                Usuario = _AM_USUARIO.Usuario,
                Contrasena = _AM_USUARIO.Contrasena,
                Id_Persona = _AM_USUARIO.Id_Persona,
                Id_Rol = _AM_USUARIO.Id_Rol,
                Id_Estado = _AM_USUARIO.Id_Estado
            };

            try
            {
                // var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                                   // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnusuario.ACTUALIZAR_USUARIO(usuarioModificado, idUsuario, out resultado, out mensaje);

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
        // método para listar todos los usuarios
        [HttpGet("Listar_Usuarios")]
        public ActionResult<List<CE_USUARIOS>> ListarUsuarios()
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var resultado_lista = _cnusuario.LISTAR_USUARIOS(out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado); // SP devolvió error o no hay usuarios

                return Ok(resultado_lista); // Lista válida retornada
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar usuarios: " + ex.Message;
                return StatusCode(500, _Resultado); // Error interno del servidor
            }
        }

        // método para filtrar usuarios por nombre
        [HttpGet("Filtrar_Usuario")]
        public ActionResult<List<CE_USUARIOS>> FiltrarUsuario(string usuario)
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();

            CE_USUARIOS filtro = new CE_USUARIOS
            {
                Usuario = usuario
            };

            try
            {
                var resultado_lista = _cnusuario.FILTRAR_USUARIOS_NOMBRE(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado); // SP devolvió error o no se encontraron coincidencias

                return Ok(resultado_lista); // Lista filtrada retornada
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar usuarios: " + ex.Message;
                return StatusCode(500, _Resultado); // Error interno del servidor
            }
        }
        // método para buscar usuario por ID
        [HttpGet("Buscar_Usuario_por_Id")]
        public ActionResult<List<CE_USUARIOS>> BuscarUsuarioPorId(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            CE_USUARIOS filtro = new CE_USUARIOS
            {
                Id_Usuario = id
            };

            try
            {
                var resultado_filtro = _cnusuario.BUSCAR_USUARIO_POR_ID(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado); // SP devolvió error o no se encontró el usuario

                return Ok(resultado_filtro); // Usuario encontrado
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar usuario por ID: " + ex.Message;
                return StatusCode(500, _Resultado); // Error interno del servidor
            }
        }
    }
}