using CAPA_ENTIDAD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTIDAD
{
    public class CE_Puesto
    {
        public int? Id_Puesto { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public Decimal? Salario { get; set; }
        public  DateTime? Fecha_Creacion { get;  set; } // Fecha_Creacion DATETIME
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Departamento { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}
