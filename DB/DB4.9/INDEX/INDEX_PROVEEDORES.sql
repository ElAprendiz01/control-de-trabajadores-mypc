USE Registro_De_Empleado_MyPC;
GO

CREATE NONCLUSTERED INDEX IDX_Tbl_Proveedores_RUC
ON Tbl_Proveedores (RUC);
GO