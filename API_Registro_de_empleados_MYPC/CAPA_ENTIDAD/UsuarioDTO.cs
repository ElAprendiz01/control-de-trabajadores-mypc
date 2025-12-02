using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTIDAD
{
    public class UsuarioDTO
    {
        public int Id_Persona { get; set; }
        public string Usuario { get; set; }
        public string Contrasena{ get; set; }
        public int Id_rol {  get; set; }

        public string? Rol { get; set; }
        public int? Id_Estado { get; set; }

        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
    }
   
}
