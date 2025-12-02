namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_ESTADOS
    {
        public int? Id_Estado { get; set; }
        public string? Estado { get; set; }
        public DateTime? Fecha_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public bool? Activo { get; set; }
    }
}
