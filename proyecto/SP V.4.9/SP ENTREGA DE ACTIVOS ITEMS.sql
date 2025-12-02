USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_ENTREGA_ACTIVOS_ITEM_4_9_EXT
(
    @Id_Item INT = NULL,
    @Id_Entrega INT = NULL,
    @Id_Inventario INT = NULL,
    @Cantidad INT = NULL,
    @Accion INT,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1 insertar ítem + rebajar stock
    IF @Accion = 1
    BEGIN
        -- parámetros requeridos
        IF @Id_Entrega IS NULL OR @Id_Inventario IS NULL OR @Cantidad IS NULL OR @Cantidad <= 0
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro faltan datos o cantidad inválida.';
            RETURN;
        END

        -- entrega existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Entrega_Activos WHERE Id_Entrega = @Id_Entrega)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro esa entrega no existe.';
            RETURN;
        END

        -- inventario válido
        DECLARE @StockActual INT;
        SELECT @StockActual = Cantidad FROM Tbl_Inventario WHERE Id_Inventario = @Id_Inventario;

        IF @StockActual IS NULL
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro ese inventario no existe.';
            RETURN;
        END

        -- stock suficiente
        IF @StockActual < @Cantidad
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro no hay stock suficiente.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Entrega_Activos_Item (
                Id_Entrega, Id_Inventario, Cantidad
            )
            VALUES (
                @Id_Entrega, @Id_Inventario, @Cantidad
            );

            UPDATE Tbl_Inventario
            SET
                Cantidad = Cantidad - @Cantidad,
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = 1
            WHERE Id_Inventario = @Id_Inventario;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'ítem registrado y stock actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 listado por entrega
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Entrega IS NULL OR @Id_Entrega = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro pasá el Id_Entrega.';
            RETURN;
        END

        SELECT * FROM Tbl_Entrega_Activos_Item WITH (NOLOCK)
        WHERE Id_Entrega = @Id_Entrega
        ORDER BY Id_Item ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro esa entrega no tiene ítems.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'ítems listados por entrega.';
    END

    -- 3 consulta exacta por item
    ELSE IF @Accion = 3
    BEGIN
        IF @Id_Item IS NULL OR @Id_Item = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro necesito el Id_Item.';
            RETURN;
        END

        SELECT * FROM Tbl_Entrega_Activos_Item WITH (NOLOCK)
        WHERE Id_Item = @Id_Item;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese ítem no existe.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta lista.';
    END

    -- acción inválida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO