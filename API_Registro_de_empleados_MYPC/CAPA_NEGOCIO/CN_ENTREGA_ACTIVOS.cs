using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_NEGOCIO
{
    public class CN_ENTREGA_ACTIVOS
    {
        private readonly CD_ENTREGA_ACTIVOS _cdENTREGA_ACTIVOo;

        public CN_ENTREGA_ACTIVOS(IConfiguration configuration)
        {
            _cdENTREGA_ACTIVOo = new CD_ENTREGA_ACTIVOS(configuration);
        }
        #region INSERTAR_ENTREGA
        public void INSERTAR_ENTREGA(CE_ENTREGA_ACTIVO obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Asignar valores de auditoría
            obj.Id_Creador = idUsuario;
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdENTREGA_ACTIVOo.INSERTAR_ENTREGA(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al insertar entrega: " + ex.Message;
            }
        }
        #endregion

        #region ACTUALIZAR_ENTREGA
        public void ACTUALIZAR_ENTREGA(CE_ENTREGA_ACTIVO obj, int idUsuario, out int resultado, out string mensaje)
        {
            // Solo modificador cambia
            obj.Id_Modificador = idUsuario;

            try
            {
                _cdENTREGA_ACTIVOo.ACTUALIZAR_ENTREGA(obj, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                resultado = -1;
                mensaje = "Error al actualizar entrega: " + ex.Message;
            }
        }
        #endregion

        #region LISTAR_ENTREGAS
        public List<CE_ENTREGA_ACTIVO> LISTAR_ENTREGAS(out int resultado, out string mensaje)
        {
            try
            {
                return _cdENTREGA_ACTIVOo.LISTAR_ENTREGAS(out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar entregas: " + ex.Message);
            }
        }
        #endregion

        #region FILTRAR_ENTREGAS_POR_FECHA
        public List<CE_ENTREGA_ACTIVO> FILTRAR_ENTREGAS(CE_ENTREGA_ACTIVO filtro, out int resultado, out string mensaje)
        {
            try
            {
                return _cdENTREGA_ACTIVOo.FILTRAR_ENTREGAS(filtro, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al filtrar entregas: " + ex.Message);
            }
        }
        #endregion

        #region BUSCAR_ENTREGA_POR_ID
        public List<CE_ENTREGA_ACTIVO> BUSCAR_ENTREGA_POR_ID(CE_ENTREGA_ACTIVO filtro, out int resultado, out string mensaje)
        {
            try
            {
                return _cdENTREGA_ACTIVOo.BUSCAR_ENTREGA_POR_ID(filtro, out resultado, out mensaje);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar entrega por ID: " + ex.Message);
            }
        }
        #endregion

    }
}
