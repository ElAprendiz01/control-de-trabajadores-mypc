using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using API_Registro_de_empleados_MYPC.Security;
using API_Registro_de_empleados_MYPC.Apis_models; // Carpeta donde está tu atributo personalizado
/*
namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PERMISOSController : ControllerBase
    {
        private readonly CN_PERMISOS cN_PERMISOS;

        public PERMISOSController(IConfiguration configuration)
        {
            cN_PERMISOS = new CN_PERMISOS(configuration);
        }

        [Authorize]
        [HasGlobalPermission(OperationType.Create)]
        [HttpPost("insertar")]
        public IActionResult INSERTAR_PERMISO([FromBody] AM_PERMISOS _AM_PERMISO)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado = -1;
            string mensaje = "Operación no iniciada.";

            try
            {
                // Extraemos el Id del usuario desde el token
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "userid");
                // int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                int idUsuario = 7;

                // Mapear AM → CE
                CE_PERMISOS nuevoPermiso = new CE_PERMISOS
                {
                    Clave = _AM_PERMISO.Clave,
                    Descripcion = _AM_PERMISO.Descripcion,
                    Id_Creador = idUsuario,
                    Id_Modificador = idUsuario
                };

                // Llamada a capa de negocio
                cN_PERMISOS.INSERTAR_PERMISO(nuevoPermiso, idUsuario, out resultado, out mensaje);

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
    }
}*/