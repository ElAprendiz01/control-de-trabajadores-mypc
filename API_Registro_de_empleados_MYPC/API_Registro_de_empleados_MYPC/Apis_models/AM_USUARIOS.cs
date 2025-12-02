namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_USUARIOS
    {
        public int? Id_Usuario { get; set; }
        public string? Usuario { get; set; }
        public string? Contrasena { get; set; }
        public int? Id_Persona { get; set; }
        public int? Id_Rol { get; set; }
        public DateTime? Fecha_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}
