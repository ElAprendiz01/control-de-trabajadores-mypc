using API_Registro_de_empleados_MYPC.Apis_models;
using CAPA_ENTIDAD;
using CAPA_NEGOCIO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Registro_de_empleados_MYPC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PROVEEDORESController : ControllerBase
    {
        private readonly CN_PROVEEDORES _cnProveedor;
        CE_PROVEEDORES _CE_PROVEEDOR = new CE_PROVEEDORES();

        public PROVEEDORESController(IConfiguration configuration)
        {
            _cnProveedor = new CN_PROVEEDORES(configuration);
        }

        //  Listar todos
        [HttpGet("Listar_proveedores")]
        public ActionResult<List<CE_PROVEEDORES>> Listar_proveedores()
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            try
            {
                var lista = _cnProveedor.LISTAR_PROVEEDORES(out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al listar proveedores: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        //  Filtrar por RUC
        [HttpGet("Filtrar_proveedores_por_ruc")]
        public ActionResult<List<CE_PROVEEDORES>> Filtrar_por_ruc(string ruc)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            var filtro = new CE_PROVEEDORES { RUC = ruc };

            try
            {
                var lista = _cnProveedor.FILTRAR_PROVEEDOR_POR_RUC(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al filtrar por RUC: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        //  Buscar por ID
        [HttpGet("Buscar_proveedor_por_id")]
        public ActionResult<List<CE_PROVEEDORES>> Buscar_por_id(int id)
        {
            int resultado;
            string mensaje;
            AM_Resultado _Resultado = new AM_Resultado();
            var filtro = new CE_PROVEEDORES { Id_Proveedor = id };

            try
            {
                var lista = _cnProveedor.BUSCAR_PROVEEDOR_POR_ID(filtro, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                if (resultado != 0 || lista == null || lista.Count == 0)
                    return BadRequest(_Resultado);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al consultar proveedor por ID: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        //  Insertar proveedor
        [HttpPost("Insertar_proveedor")]
        public ActionResult Insertar_proveedor([FromBody] AM_PROVEEDORES modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var entidad = new CE_PROVEEDORES
            {
                Id_Persona = modelo.Id_Persona,
                Id_Contacto = modelo.Id_Contacto,
                Id_Direccion = modelo.Id_Direccion,
                RUC = modelo.RUC,
                Id_Estado = modelo.Id_Estado
            };

            try
            {
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnProveedor.INSERTAR_PROVEEDOR(entidad, idUsuario, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al insertar proveedor: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }

        //  Actualizar proveedor
        [HttpPut("Actualizar_proveedor")]
        public ActionResult Actualizar_proveedor([FromBody] AM_PROVEEDORES modelo)
        {
            AM_Resultado _Resultado = new AM_Resultado();
            int resultado;
            string mensaje;

            var entidad = new CE_PROVEEDORES
            {
                Id_Proveedor = modelo.Id_Proveedor,
                Id_Persona = modelo.Id_Persona,
                Id_Contacto = modelo.Id_Contacto,
                Id_Direccion = modelo.Id_Direccion,
                RUC = modelo.RUC,
                Id_Estado = modelo.Id_Estado
            };

            try
            {
                //var claim = User.Claims.FirstOrDefault(c => c.Type == "Id_Usuario");
                int idUsuario = 7; // prueba temporal manual
                //int idUsuario = claim != null ? int.Parse(claim.Value) : 0;

                _cnProveedor.ACTUALIZAR_PROVEEDOR(entidad, idUsuario, out resultado, out mensaje);
                _Resultado.resultado = resultado;
                _Resultado.mensaje = mensaje;

                return resultado == 0 ? Ok(_Resultado) : BadRequest(_Resultado);
            }
            catch (Exception ex)
            {
                _Resultado.resultado = -1;
                _Resultado.mensaje = "Error al actualizar proveedor: " + ex.Message;
                return StatusCode(500, _Resultado);
            }
        }


    }
}