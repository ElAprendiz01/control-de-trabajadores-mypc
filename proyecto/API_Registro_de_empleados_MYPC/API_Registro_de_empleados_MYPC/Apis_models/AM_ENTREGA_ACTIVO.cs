namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_ENTREGA_ACTIVO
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
