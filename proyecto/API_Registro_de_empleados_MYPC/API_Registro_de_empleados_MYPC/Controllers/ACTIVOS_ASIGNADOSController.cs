using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ACTIVOS_ASIGNADOSController : ControllerBase
    {
        private readonly CN_ACTIVOS_ASIGNADOS _cnActivo;
        CE_ACTIVOS_ASIGNADOS _CE_ACTIVO = new CE_ACTIVOS_ASIGNADOS();
        string mensaje;
        int resultado;

        public ACTIVOS_ASIGNADOSController(IConfiguration configuration)
        {
            _cnActivo = new CN_ACTIVOS_ASIGNADOS(configuration);
        }

        // Listar activos asignados
        [HttpGet("Listar_activos_asignados")]
        public ActionResult<List<CE_ACTIVOS_ASIGNADOS>> Listar_activos()
        {
            string mensaje;
            int resultado;
            AM_Resultado _Resultado = new AM_Resultado();
            try
            {

                var resultado_LISTA = _cnActivo.LISTAR_ACTIVOS_ASIGNADOS( out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;
                if (resultado != 0 || resultado_LISTA == null || resultado_LISTA.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_LISTA);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar estados: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        // Filtrar por código interno
        [HttpGet("Filtrar_activos_asignados")]
        public ActionResult<List<CE_ACTIVOS_ASIGNADOS>> Filtrar_activos(int id_persona)
        {
            _CE_ACTIVO.Id_Persona = id_persona;
            string mensaje;
            int resultado;
            AM_Resultado _resultado = new AM_Resultado();


            try
            {
                var resultado_lista = _cnActivo.FILTRAR_ACTIVOS_ASIGNADOS(_CE_ACTIVO ,out resultado, out mensaje);
                _resultado.resultado = resultado;
                _resultado.mensaje = mensaje;
                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_resultado);

                return Ok(resultado_lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al filtrar activos asignados." });
            }
        }

        // Insertar activo asignado
        [HttpPost("Insertar_activo_asignado")]
        public ActionResult Insertar_activo([FromBody] Apis_models.AM_ACTIVOS_ASIGNADOS _AM_ACTIVO)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_ACTIVO.Id_Persona = _AM_ACTIVO.Id_Persona;
            _CE_ACTIVO.Id_Entrega = _AM_ACTIVO.Id_Entrega;
            _CE_ACTIVO.Tipo_Activo = _AM_ACTIVO.Tipo_Activo;
            _CE_ACTIVO.Codigo_Interno = _AM_ACTIVO.Codigo_Interno;
                _CE_ACTIVO.Fecha_Devolucion = _AM_ACTIVO.Fecha_Devolucion;
            _CE_ACTIVO.Id_Estado = _AM_ACTIVO.Id_Estado;

            try
            {
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnActivo.INSERTAR_ACTIVO_ASIGNADO(_CE_ACTIVO, idUsuario, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;
                return Ok(_Resultado);
            }
            catch (Exception)
            {
                return BadRequest("Error al insertar el activo asignado.");
            }
        }

        // Actualizar activo asignado
        [HttpPut("Actualizar_activo_asignado")]
        public ActionResult Actualizar_activo([FromBody] Apis_models.AM_ACTIVOS_ASIGNADOS _AM_ACTIVO)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_ACTIVO.Id_ActivoAsignado = _AM_ACTIVO.Id_ActivoAsignado;
            _CE_ACTIVO.Id_Persona = _AM_ACTIVO.Id_Persona;
            _CE_ACTIVO.Id_Entrega = _AM_ACTIVO.Id_Entrega;
            _CE_ACTIVO.Tipo_Activo = _AM_ACTIVO.Tipo_Activo;
            _CE_ACTIVO.Codigo_Interno = _AM_ACTIVO.Codigo_Interno;
            _CE_ACTIVO.Fecha_Asignacion = _AM_ACTIVO.Fecha_Asignacion;
            _CE_ACTIVO.Fecha_Devolucion = _AM_ACTIVO.Fecha_Devolucion;
            _CE_ACTIVO.Id_Modificador = _AM_ACTIVO.Id_Modificador;
            _CE_ACTIVO.Id_Estado = _AM_ACTIVO.Id_Estado;

            try
            {
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnActivo.ACTUALIZAR_ACTIVO_ASIGNADO(_CE_ACTIVO, idUsuario, out resultado, out mensaje);
               
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;
                return Ok(_Resultado);
            }
            catch (Exception)
            {
                return BadRequest(_Resultado);
            }
        }
        [HttpGet("Buscar_activos_asignados_por_ID")]
        public ActionResult <List<CE_ACTIVOS_ASIGNADOS>> buscar_activos_asignado_por_ID(int id_activos_Asignado)
        {
            int resultado;
            string mensaje;
            AM_Resultado _resultado = new AM_Resultado();
            CE_ACTIVOS_ASIGNADOS filtro_id = new CE_ACTIVOS_ASIGNADOS { Id_ActivoAsignado = id_activos_Asignado };
            try
            {
                var filtro_porID = _cnActivo.FILTRAR_por_ID_ACTIVOS_ASIGNADOS(filtro_id, out resultado, out mensaje);
                _resultado.resultado = resultado;
                _resultado.mensaje = mensaje;
                if (resultado != 0 || filtro_porID == null || filtro_porID.Count == 0)
                    return BadRequest(_resultado );
                return BadRequest(filtro_porID);


            }
            catch (Exception ex)
            {
                _resultado.resultado = -1;
                _resultado.mensaje = "Error al consultar estado por ID: " + ex.Message;
                return StatusCode(500, _resultado);
            }
        }
    }
}