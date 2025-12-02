USE Registro_De_Empleado_MyPC;

CREATE NONCLUSTERED INDEX IDX_Tbl_Inventario_IdProducto
ON Tbl_Inventario (Id_Producto);
GO