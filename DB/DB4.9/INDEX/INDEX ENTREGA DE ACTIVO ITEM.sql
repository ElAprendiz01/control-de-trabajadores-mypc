
USE Registro_De_Empleado_MyPC;


CREATE NONCLUSTERED INDEX IDX_Entrega_Activos_Item_Entrega
ON Tbl_Entrega_Activos_Item (Id_Entrega);
GO