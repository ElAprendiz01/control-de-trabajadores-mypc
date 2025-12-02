USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_INVENTARIO_4_9_EXT
(
    @Id_Inventario INT = NULL,
    @Id_Producto INT = NULL,
    @Accion INT,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1 consulta general
    IF @Accion = 1
    BEGIN
        SELECT * FROM Tbl_Inventario WITH (NOLOCK)
        ORDER BY Id_Inventario ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro no hay inventario registrado.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado de inventario completo.';
    END

    -- 2 filtrado por producto
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Producto IS NULL OR @Id_Producto = 0
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro pasá el Id_Producto.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Tbl_Producto WHERE Id_Producto = @Id_Producto)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ese producto no existe.';
            RETURN;
        END

        SELECT * FROM Tbl_Inventario WITH (NOLOCK)
        WHERE Id_Producto = @Id_Producto
        ORDER BY Id_Inventario DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro no hay inventario para ese producto.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'inventario filtrado por producto.';
    END

    -- 3 búsqueda exacta
    ELSE IF @Accion = 3
    BEGIN
        IF @Id_Inventario IS NULL OR @Id_Inventario = 0
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá el Id_Inventario.';
            RETURN;
        END

        SELECT * FROM Tbl_Inventario WITH (NOLOCK)
        WHERE Id_Inventario = @Id_Inventario;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro ese registro de inventario no existe.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta de inventario lista.';
    END

    -- acción inválida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO