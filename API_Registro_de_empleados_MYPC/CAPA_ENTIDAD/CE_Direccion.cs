using CAPA_ENTIDAD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTIDAD
{
    public class CE_Direccion
    {
        public int? Id_Direccion { get; set; }
        public int? Id_Persona { get; set; }
        public string? Calle { get; set; }
        public string? Ciudad { get; set; }

        public string? Codigo_Postal { get; set; }
       
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}

