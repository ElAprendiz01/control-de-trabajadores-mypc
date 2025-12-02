using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CAPA_DATO;
using CAPA_ENTIDAD;
using Microsoft.Extensions.Configuration;

namespace CAPA_NEGOCIO
{
    public class CN_ROLES
    {
        private readonly CD_ROLES _cdRol;

        public CN_ROLES(IConfiguration configuration)
        {
            _cdRol = new CD_ROLES(configuration);
        }

        // Método para insertar
        public void INSERTAR_ROL(CE_ROLES OBJ)
        {
            try
            {
                _cdRol.INSERTAR_ROL(OBJ);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al insertar el rol: " + EX.Message);
            }
        }

        // Método para actualizar
        public void ACTUALIZAR_ROL(CE_ROLES OBJ)
        {
            try
            {
                _cdRol.ACTUALIZAR_ROL(OBJ);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al actualizar el rol: " + EX.Message);
            }
        }

        // Método para listar
        public List<CE_ROLES> LISTAR_ROL()
        {
            try
            {
                return _cdRol.LISTAR_ROL();
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar los roles: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_ROLES> FILTRAR_ROL(CE_ROLES OBJ)
        {
            try
            {
                return _cdRol.FILTRAR_ROL(OBJ);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar roles: " + EX.Message);
            }
        }
    }
}