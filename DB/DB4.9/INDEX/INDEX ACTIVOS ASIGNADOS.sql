USE Registro_De_Empleado_MyPC;
GO

CREATE NONCLUSTERED INDEX IDX_ActivosAsignados_IdPersona
ON Tbl_Activos_Asignados (Id_Persona);
GO