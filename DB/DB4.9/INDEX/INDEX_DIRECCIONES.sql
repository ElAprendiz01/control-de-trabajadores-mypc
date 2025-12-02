USE Registro_De_Empleado_MyPC;
GO

CREATE NONCLUSTERED INDEX IDX_Tbl_Direcciones_IdPersona
ON Tbl_Direcciones (Id_Persona);
GO