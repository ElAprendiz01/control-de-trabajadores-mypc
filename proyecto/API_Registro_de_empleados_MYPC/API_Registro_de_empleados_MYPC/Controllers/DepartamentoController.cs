using Microsoft.AspNetCore.Mvc;
using CAPA_NEGOCIO;
using CAPA_ENTIDAD;
using API_Registro_de_empleados_MYPC.Apis_models;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentoController : ControllerBase
    {
        private readonly CN_Departamento _cnDepartamento;
        private CE_Departamento _CE_Departamento = new CE_Departamento();

        public DepartamentoController(IConfiguration configuration)
        {
            _cnDepartamento = new CN_Departamento(configuration);
        }

        [HttpGet("Listar_departamento")]
        public ActionResult<List<CE_Departamento>> Listar_departamento()
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            try
            {
                var lista = _cnDepartamento.LISTAR_DEPARTAMENTO( out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar departamentos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Filtrar_departamento")]
        public ActionResult<List<CE_Departamento>> Filtrar_departamento(string nombre)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            _CE_Departamento.Nombre = nombre;

            try
            {
                var lista = _cnDepartamento.FILTRAR_DEPARTAMENTO(_CE_Departamento, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar departamentos: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpGet("Buscar_departamento_por_id")]
        public ActionResult <List<CE_Departamento>> Buscar_departamento_por_id(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_Departamento filtro = new CE_Departamento { Id_Departamento = id };

            try
            {
                var lista = _cnDepartamento.BUSCAR_DEPARTAMENTO_POR_ID(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al buscar departamento por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPost("Insertar_departamento")]
        public ActionResult Insertar_departamento([FromBody] AM_Departamento modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            _CE_Departamento.Nombre = modelo.Nombre;
            _CE_Departamento.Descripcion = modelo.Descripcion;
            _CE_Departamento.Id_Estado = modelo.Id_Estado;

            try
            {    // Recuperar Id del usuario autenticado
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                _cnDepartamento.INSERTAR_DEPARTAMENTO(_CE_Departamento, idUsuario, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al insertar departamento: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        [HttpPut("Actualizar_departamento")]
        public ActionResult Actualizar_departamento([FromBody] AM_Departamento modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            _CE_Departamento.Id_Departamento = modelo.Id_Departamento;
            _CE_Departamento.Nombre = modelo.Nombre;
            _CE_Departamento.Descripcion = modelo.Descripcion;
            _CE_Departamento.Id_Estado = modelo.Id_Estado;
            _CE_Departamento.Id_Modificador = modelo.Id_Modificador;

            try
            {
                // Recuperar Id del usuario autenticado
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                _cnDepartamento.ACTUALIZAR_DEPARTAMENTO(_CE_Departamento, idUsuario, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar departamento: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
    }
}