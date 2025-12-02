using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTIDAD
{
    public class CE_GESTIONES_PERSONALES
    {
        public int? Id_Gestion { get; set; }
        public int? Id_Persona { get; set; }
        public DateTime? Fecha_Ingreso { get; set; }
        public decimal? Dias_Vacaciones { get; set; }
        public string? Permisos { get; set; }
        public DateTime? Fecha_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }

    }
}
