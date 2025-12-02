namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_CONTRATO
    {
        public int? Id_Contrato { get; set; }
        public int? Id_Persona { get; set; }
        public int? Id_Puesto { get; set; }
        public int? Tipo_Contrato { get; set; }
        public DateTime? Fecha_Inicio { get; set; }
        public DateTime? Fecha_Fin { get; set; }
        public DateTime? Fecha_Creacion { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public int? Id_Creador { get; set; }
        public int? Id_Modificador { get; set; }
        public int? Id_Estado { get; set; }
    }
}
