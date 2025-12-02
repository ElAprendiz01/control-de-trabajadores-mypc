namespace API_Registro_de_empleados_MYPC.Apis_models
{
    public class AM_PRODUCTO
    {
   
            public int? Id_Producto { get; set; }
            public int? Id_Proveedor { get; set; }
            public string? Detalle { get; set; }
            public string? Codigo_Producto { get; set; }
            public int? Id_Marca { get; set; }
            public int? Id_Tipo_Producto { get; set; }
            public DateTime? Fecha_Ingreso { get; set; }
            public DateTime? Fecha_Creacion { get; set; }
            public DateTime? Fecha_Modificacion { get; set; }
            public int? Cantidad_Inicial { get; set; }

        public DateTime?  fecha_vence { get; set; }
        public int? Id_Creador { get; set; }
            public int? Id_Modificador { get; set; }
            public int? Id_Estado { get; set; }
        

    }
}
