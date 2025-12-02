namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_PROVEEDORES
    {
        public int? Id_Proveedor { get; set; }
        public int? Id_Persona { get; set; }
        public int? Id_Contacto { get; set; }
        public int? Id_Direccion { get; set; }
        public string? RUC { get; set; }
        public DateTime? Fecha_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}
