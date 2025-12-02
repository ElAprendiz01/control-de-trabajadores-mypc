namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_ROLES
    {

        public int? Id_Rol { get; set; }
        public string? Nombre { get; set; }
        public string? Descripción { get; set; }
        public DateTime? Fecha_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}
