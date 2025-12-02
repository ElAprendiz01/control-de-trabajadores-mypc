using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTIDAD
{
    public class CE_ENTREGA_ITEM
    {
        public int? Id_Item { get; set; }
        public int? Id_Entrega { get; set; }
        public int? Id_Inventario { get; set; }
        public int? Cantidad { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }

    }
}
