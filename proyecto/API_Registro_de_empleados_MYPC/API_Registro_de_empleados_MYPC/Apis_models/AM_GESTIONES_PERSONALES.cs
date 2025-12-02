namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_GESTIONES_PERSONALES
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
