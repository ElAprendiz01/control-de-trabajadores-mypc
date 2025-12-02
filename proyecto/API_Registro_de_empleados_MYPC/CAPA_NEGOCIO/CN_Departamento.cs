using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace CAPA_NEGOCIO
{
    public class CN_Departamento
    {
        private readonly CD_Departamento _cdDepartamento;

        public CN_Departamento(IConfiguration configuration)
        {
            _cdDepartamento = new CD_Departamento(configuration);
        }

        public void INSERTAR_DEPARTAMENTO(CE_Departamento obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;
            try
            {
                _cdDepartamento.INSERTAR_DEPARTAMENTO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar departamento: " + ex.Message;
            }
        }

        public void ACTUALIZAR_DEPARTAMENTO(CE_Departamento obj, int idUsuario, out int resultado, out string mensaje)
        {
            obj.Id_Modificador = idUsuario;
            try
            {
                _cdDepartamento.ACTUALIZAR_DEPARTAMENTO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar departamento: " + ex.Message;
            }
        }

        public List<CE_Departamento> LISTAR_DEPARTAMENTO(out int resultado, out string mensaje)
        {
            try
            {
                return _cdDepartamento.LISTAR_DEPARTAMENTO(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar departamentos: " + ex.Message);
            }
        }

        public List<CE_Departamento> FILTRAR_DEPARTAMENTO(CE_Departamento obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdDepartamento.FILTRAR_DEPARTAMENTO(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar departamentos: " + ex.Message);
            }
        }

        public List<CE_Departamento> BUSCAR_DEPARTAMENTO_POR_ID(CE_Departamento obj, out int resultado, out string mensaje)
        {
            try
            {
                return _cdDepartamento.BUSCAR_DEPARTAMENTO_POR_ID(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar departamento por ID: " + ex.Message);
            }
        }
    }
}