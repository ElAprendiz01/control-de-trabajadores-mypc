namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_ACTIVOS_ASIGNADOS
    {
        public int? Id_ActivoAsignado { get; set; }
        public int? Id_Persona { get; set; }
        public int? Tipo_Activo { get; set; }
        public int? Id_Entrega { get; set; }
        public string? Codigo_Interno { get; set; }
        public DateTime? Fecha_Asignacion { get; set; }
        public DateTime? Fecha_Devolucion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}
