USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER TRIGGER TRG_Producto_AgregarInventario
ON Tbl_Producto
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Tbl_Inventario (
        Id_Producto, Cantidad, Fecha_Vencimiento, Fecha_Ingreso,
        Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado
    )
    SELECT 
        i.Id_Producto,
        0,              -- Sin stock aún
        NULL,           -- Vencimiento (si aplica)
        NULL,           -- Fecha de ingreso manual posterior
        GETDATE(), GETDATE(),
        1, 1,
        1               -- Estado activo
    FROM inserted i;
END;
GO