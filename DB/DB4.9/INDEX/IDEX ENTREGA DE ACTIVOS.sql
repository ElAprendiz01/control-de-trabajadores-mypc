USE Registro_De_Empleado_MyPC;
GO

CREATE NONCLUSTERED INDEX IDX_EntregaActivos_Fecha
ON Tbl_Entrega_Activos (Fecha_Entrega);
GO