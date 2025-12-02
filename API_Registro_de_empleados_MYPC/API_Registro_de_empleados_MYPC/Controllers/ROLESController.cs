using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ROLESController : ControllerBase
    {
        private readonly CN_ROLES _cnRol;
        CE_ROLES _CE_ROL = new CE_ROLES();

        public ROLESController(IConfiguration configuration)
        {
            _cnRol = new CN_ROLES(configuration);
        }
        // Listar todos los roles
        [HttpGet("Listar_roles")]
        public ActionResult<List<CE_ROLES>> Listar_roles()
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var resultado_lista = _cnRol.LISTAR_ROLES(out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar roles: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Filtrar roles por nombre
        [HttpGet("Filtrar_roles")]
        public ActionResult<List<CE_ROLES>> Filtrar_roles(string nombre)
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_ROL.Nombre = nombre;

            try
            {
                var resultado_lista = _cnRol.FILTRAR_ROLES_POR_NOMBRE(_CE_ROL, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar roles: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Insertar nuevo rol
        [HttpPost("insertarRol")]
        public ActionResult Insertar_rol([FromBody] AM_ROLES _AM_ROL)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            CE_ROLES nuevoRol = new CE_ROLES
            {
                Nombre = _AM_ROL.Nombre,
                Descripción = _AM_ROL.Descripción,
                Id_Estado = _AM_ROL.Id_Estado
            };

            try
            {
                int idUsuario = 7; // prueba temporal manual

                _cnRol.INSERTAR_ROL(nuevoRol, idUsuario, out resultado, out mensaje);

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

        // Actualizar rol existente
        [HttpPut("actualizarRol")]
        public ActionResult Actualizar_rol([FromBody] AM_ROLES _AM_ROL)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            CE_ROLES rolModificado = new CE_ROLES
            {
                Id_Rol = _AM_ROL.Id_Rol,
                Nombre = _AM_ROL.Nombre,
                Descripción = _AM_ROL.Descripción,
                Id_Estado = _AM_ROL.Id_Estado
            };

            try
            {
                int idUsuario = 7; // prueba temporal manual

                _cnRol.ACTUALIZAR_ROL(rolModificado, idUsuario, out resultado, out mensaje);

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

        // Buscar rol por ID
        [HttpGet("Buscar_rol_por_id")]
        public ActionResult<List<CE_ROLES>> BuscarRolPorId(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_ROLES rolFiltro = new CE_ROLES { Id_Rol = id };

            try
            {
                var resultado_filtro = _cnRol.BUSCAR_ROL_POR_ID(rolFiltro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_filtro);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar rol por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

    }
}
