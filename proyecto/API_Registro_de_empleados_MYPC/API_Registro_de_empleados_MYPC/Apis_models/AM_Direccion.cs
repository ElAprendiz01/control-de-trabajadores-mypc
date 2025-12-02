namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_Direccion
    {
        public int? Id_Direccion { get; set; }
        public int? Id_Persona { get; set; }
        public string? Calle { get; set; }
        public string? Ciudad { get; set; }

        public string? Codigo_Postal { get; set; }

        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}
