
using API_Registro_de_empleados_MYPC.Apis_models;
using CAPA_DATO;
using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PuestoController : ControllerBase
    {
        private readonly CN_Puesto _cnPuesto;
        CE_Puesto _CE_Puesto = new CE_Puesto();

        public PuestoController(IConfiguration configuration)
        {
            _cnPuesto = new CN_Puesto(configuration);
        }

        [HttpGet("Listar_Puesto")]
        public ActionResult<List<CE_Puesto>> Listar_Puesto()
        {

            int resultado;
            string mensaje;
            AM_Resultado _AM_resultado = new AM_Resultado();
            try
            {
                var lista_puesto = _cnPuesto.CN_Listar_Puesto(out resultado, out mensaje);
                _AM_resultado.resultado = resultado;
                _AM_resultado.mensaje = mensaje;
                if (resultado !=0 || lista_puesto == null || lista_puesto.Count == 0)
                     return BadRequest(resultado);
                return Ok(lista_puesto);

            }
            catch (Exception ex)
            {

                _AM_resultado.resultado = -1;
                _AM_resultado.mensaje = "Error al listar estados: " + ex.Message;
                return StatusCode(500, _AM_resultado);
            }
       




        }

        [HttpGet("Filtrar_Puesto")]
        public ActionResult<List<CE_Puesto>> Filtrar_puesto(string Nombre)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_Puesto _CE_PUESTO = new CE_Puesto { Nombre = Nombre };

            try
            {
                var resultado_lista = _cnPuesto.Filtrar_Puesto(_CE_PUESTO, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_lista == null || resultado_lista.Count == 0)
                    return BadRequest(_Resultado); // No hay resultados válidos o SP falló

                return Ok(resultado_lista); // Lista válida retornada
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar puesto: " + ex.Message;
                return StatusCode(500, _Resultado); // Error en servidor
            }
        }

        [HttpPost("Insertar_Puesto")]
        public ActionResult Insertar([FromBody] Apis_models.AM_Puesto modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            _CE_Puesto.Nombre = modelo.Nombre;
            _CE_Puesto.Descripcion = modelo.Descripcion;
            _CE_Puesto.Salario = modelo.Salario;
            _CE_Puesto.Id_Departamento = modelo.Id_Departamento;
            _CE_Puesto.Id_Creador = modelo.Id_Creador;
            _CE_Puesto.Id_Modificador = modelo.Id_Modificador;
            _CE_Puesto.Id_Estado = modelo.Id_Estado;



            try
            {
                // Recuperar Id del usuario autenticado
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                _cnPuesto.Insertar_Puesto(_CE_Puesto, idUsuario, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar puesto: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
        //fata pribar este desde swgger 
        [HttpPut("Actualizar_Puesto")]
        public ActionResult Actualizar([FromBody] Apis_models.AM_Puesto modelo)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();

            _CE_Puesto.Id_Puesto = modelo.Id_Puesto;
            _CE_Puesto.Nombre = modelo.Nombre;
            _CE_Puesto.Descripcion = modelo.Descripcion;
            _CE_Puesto.Salario = modelo.Salario;
            _CE_Puesto.Id_Departamento = modelo.Id_Departamento;
            _CE_Puesto.Id_Creador = modelo.Id_Creador;
            _CE_Puesto.Id_Modificador = modelo.Id_Modificador;
            _CE_Puesto.Id_Estado = modelo.Id_Estado;



            try
            {
                // Recuperar Id del usuario autenticado
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;
                _cnPuesto.Actualizar_Puesto(_CE_Puesto,idUsuario, out resultado, out mensaje); 
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar puesto: " + ex.Message;
                return StatusCode(500, _Resultado);
            }


        }
        [HttpGet("Buscar_puesto_por_id")]
        public ActionResult<List<CE_Puesto>> Buscar_Puesto_Por_Id(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            CE_Puesto filtro = new CE_Puesto { Id_Puesto = id };

            try
            {
                var resultado_filtro = _cnPuesto.BUSCAR_PUESTO_POR_ID(filtro, out resultado, out mensaje);

                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || resultado_filtro == null || resultado_filtro.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(resultado_filtro);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar puesto por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }
    }
}
