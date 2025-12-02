/*using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Gestión de Roles")]

    public class ROLESController : ControllerBase
    {
        private readonly CN_ROLES _cnRol;
        CE_ROLES _CE_ROL = new CE_ROLES();

        public ROLESController(IConfiguration configuration)
        {
            _cnRol = new CN_ROLES(configuration);
        }

        // Listar roles
        [HttpGet("Listar_roles")]
        public ActionResult Listar_roles()
        {
            try
            {
                var resultado = _cnRol.LISTAR_ROL();
                if (resultado == null || resultado.Count == 0)
                    return NoContent();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Filtrar roles por nombre
        [HttpGet("Filtrar_roles")]
        public ActionResult<List<CE_ROLES>> Filtrar_roles(string nombre)
        {
            _CE_ROL.Nombre = nombre;
            try
            {
                var resultado = _cnRol.FILTRAR_ROL(_CE_ROL);
                if (resultado == null || resultado.Count == 0)
                    return NoContent();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al filtrar roles: " + ex.Message);
                return StatusCode(500, new { mensaje = "Error al filtrar roles." });
            }
        }

        // Insertar rol
        [HttpPost("Insertar_rol")]
        public ActionResult Insertar_rol([FromBody] Apis_models.AM_ROLES _AM_ROL)
        {
            _CE_ROL.Nombre = _AM_ROL.Nombre;
            _CE_ROL.Id_Creador = _AM_ROL.Id_Creador;
            _CE_ROL.Id_Modificador = _AM_ROL.Id_Modificador;
            _CE_ROL.Id_Estado = _AM_ROL.Id_Estado;

            try
            {
                _cnRol.INSERTAR_ROL(_CE_ROL);
                return Ok("Rol insertado correctamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al insertar el rol.");
            }
        }

        // Actualizar rol
        [HttpPut("Actualizar_rol")]
        public ActionResult Actualizar_rol([FromBody] Apis_models.AM_ROLES _AM_ROL)
        {
            _CE_ROL.Id_Rol = _AM_ROL.Id_Rol;
            _CE_ROL.Nombre = _AM_ROL.Nombre;
            _CE_ROL.Id_Modificador = _AM_ROL.Id_Modificador;
            _CE_ROL.Id_Estado = _AM_ROL.Id_Estado;

            try
            {
                _cnRol.ACTUALIZAR_ROL(_CE_ROL);
                return Ok("Rol actualizado correctamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al actualizar el rol.");
            }
        }
    }
}
*/