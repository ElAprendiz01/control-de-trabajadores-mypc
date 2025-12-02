using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTIDAD
{
    public class CE_ENTREGA_ACTIVO
    {
        public int? Id_Entrega { get; set; }
        public string? Observaciones { get; set; }
        public DateTime? Fecha_Entrega { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }

    }
}
