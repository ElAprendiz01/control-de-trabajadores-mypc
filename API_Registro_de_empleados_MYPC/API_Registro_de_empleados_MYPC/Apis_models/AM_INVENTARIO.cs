namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_INVENTARIO
    {
        public int? Id_Inventario { get; set; }
        public int? Id_Producto { get; set; }
        public int? Cantidad { get; set; }
        public DateTime? Fecha_Vencimiento { get; set; }
        public DateTime? Fecha_Ingreso { get; set; }
        public DateTime? Fecha_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }

    }
}
