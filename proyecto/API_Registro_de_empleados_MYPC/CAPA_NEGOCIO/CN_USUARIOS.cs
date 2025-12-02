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
    public class CN_USUARIOS
    {
        private readonly CD_USUARIOS _cdUsuario;

        public CN_USUARIOS(IConfiguration configuration)
        {
            _cdUsuario = new CD_USUARIOS(configuration);
        }

        // Método para insertar
        public void INSERTAR_USUARIO(CE_USUARIOS OBJ)
        {
            try
            {
                _cdUsuario.INSERTAR_USUARIO(OBJ);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al insertar el usuario: " + EX.Message);
            }
        }

        // Método para actualizar
        public void ACTUALIZAR_USUARIO(CE_USUARIOS OBJ)
        {
            try
            {
                _cdUsuario.ACTUALIZAR_USUARIO(OBJ);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al actualizar el usuario: " + EX.Message);
            }
        }

        // Método para listar
        public List<CE_USUARIOS> LISTAR_USUARIO()
        {
            try
            {
                return _cdUsuario.LISTAR_USUARIO();
            }
            catch (Exception EX)
            {
                throw new Exception("Error al listar los usuarios: " + EX.Message);
            }
        }

        // Método para filtrar
        public List<CE_USUARIOS> FILTRAR_USUARIO(CE_USUARIOS OBJ)
        {
            try
            {
                return _cdUsuario.FILTRAR_USUARIO(OBJ);
            }
            catch (Exception EX)
            {
                throw new Exception("Error al filtrar usuarios: " + EX.Message);
            }
        }
    }
}