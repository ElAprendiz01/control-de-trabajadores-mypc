USE Registro_De_Empleado_MyPC;
GO

CREATE NONCLUSTERED INDEX IDX_Tbl_Puesto_Nombre
ON Tbl_Puesto (Nombre);
GO