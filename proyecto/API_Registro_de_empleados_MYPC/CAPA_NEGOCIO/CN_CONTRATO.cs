using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;

namespace CAPA_NEGOCIO
{
    public class CN_CONTRATO
    {
        private readonly CD_CONTRATO _cdContrato;

        public CN_CONTRATO(IConfiguration configuration)
        {
            _cdContrato = new CD_CONTRATO(configuration);
        }

        // Método para insertar
        public void INSERTAR_CONTRATO(CE_CONTRATO OBJ , int idUsuario, out int resultado, out string mensaje)
        {
            OBJ.Id_Creador = idUsuario;
            OBJ.Id_Modificador = idUsuario;
            try
            {
                _cdContrato.INSERTAR_CONTRATO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al insertar el contrato: " + EX.Message);
            }
        }

        // Método para actualizar
        public void ACTUALIZAR_CONTRATO(CE_CONTRATO OBJ , int idUSusario, out int resultado, out string mensaje)
        {
            OBJ.Id_Modificador = idUSusario;
            try
            {
                _cdContrato.ACTUALIZAR_CONTRATO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al actualizar el contrato: " + EX.Message);
            }
        }

        // Método para listar
        public List<CE_CONTRATO> LISTAR_CONTRATO(out int resultado, out string mensaje)
        {
            try
            {
                return _cdContrato.LISTAR_CONTRATO(out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar los contratos: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_CONTRATO> FILTRAR_CONTRATO(CE_CONTRATO OBJ, out int resultado, out string mensaje )
        {
            try
            {
                return _cdContrato.FILTRAR_CONTRATO(OBJ, out resultado, out mensaje);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar contratos: " + EX.Message);
            }
        }
        public List<CE_CONTRATO> FILTRAR_POR_ID_persona(CE_CONTRATO OBJ, out int resultado, out string mensaje)
        {
            try
            {
                return _cdContrato.BUSCAR_CONTRATO_POR_ID_PERSONA(OBJ, out resultado, out mensaje);
            }
            catch (Exception ex)
            {

                throw new Exception("Error al filtrar contratos por ID: " + ex.Message);
            }

        }
    }
}