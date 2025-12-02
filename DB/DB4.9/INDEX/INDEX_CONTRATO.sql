  
USE Registro_De_Empleado_MyPC;
GO
  
  CREATE NONCLUSTERED INDEX IDX_Tbl_Contrato_IdPersona
ON Tbl_Contrato (Id_Persona);
GO