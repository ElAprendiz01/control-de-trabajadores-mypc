USE Registro_De_Empleado_MyPC;
GO

CREATE NONCLUSTERED INDEX IDX_Tbl_Gestion_Personal_IdPersona
ON Tbl_Gestion_Personal (Id_Persona);
GO