USE Registro_De_Empleado_MyPC;
GO 
CREATE OR ALTER TRIGGER TRG_ActualizarInventario_SiProductoCambia
ON Tbl_Producto
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Actualiza estado en inventario si el producto fue modificado
    UPDATE I
    SET 
        I.Id_Estado = ISNULL(p.Id_Estado, I.Id_Estado),
        I.Fecha_Modificacion = GETDATE(),
        I.Id_Modificador = 1
    FROM Tbl_Inventario I
    JOIN inserted p ON I.Id_Producto = p.Id_Producto;
END;
GO