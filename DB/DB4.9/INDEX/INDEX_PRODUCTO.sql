USE Registro_De_Empleado_MyPC;

CREATE NONCLUSTERED INDEX IDX_Tbl_Producto_IdProveedor
ON Tbl_Producto (Id_Proveedor);
GO