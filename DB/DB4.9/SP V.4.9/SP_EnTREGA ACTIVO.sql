USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_ENTREGA_ACTIVOS_4_9_EXT
(
    @Id_Entrega INT = NULL,
    @Observaciones NVARCHAR(250) = NULL,
    @Fecha_Entrega DATE = NULL,
	@Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Id_Estado INT = NULL,
    @Accion INT,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;


    -- validar estado activo
    IF @Accion IN (1, 2)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese estado no es válido o está inactivo.';
            RETURN;
        END
    END

    -- 1 insertar entrega
    IF @Accion = 1
    BEGIN
        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Entrega_Activos (
                Observaciones, Fecha_Entrega,
                Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Observaciones, ISNULL(@Fecha_Entrega, GETDATE()),
                GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'entrega registrada.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar entrega
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Entrega IS NULL OR @Id_Entrega = 0
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro pasá el Id_Entrega.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Tbl_Entrega_Activos WHERE Id_Entrega = @Id_Entrega)
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro esa entrega no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Entrega_Activos
            SET
                Observaciones = COALESCE(@Observaciones, Observaciones),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Entrega = @Id_Entrega;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'entrega actualizada.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 listado general
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Entrega_Activos WITH (NOLOCK)
        ORDER BY Id_Entrega ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no hay entregas registradas.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado completo de entregas.';
    END

    -- 4 filtrar por fecha
    ELSE IF @Accion = 4
    BEGIN
        IF @Fecha_Entrega IS NULL
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá una fecha para filtrar.';
            RETURN;
        END

        SELECT * FROM Tbl_Entrega_Activos WITH (NOLOCK)
        WHERE CONVERT(DATE, Fecha_Entrega) = CONVERT(DATE, @Fecha_Entrega)
        ORDER BY Id_Entrega DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro no hay entregas para esa fecha.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'entregas filtradas por fecha.';
    END

    -- 5 búsqueda exacta
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_Entrega IS NULL OR @Id_Entrega = 0
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro necesito el Id_Entrega.';
            RETURN;
        END

        SELECT * FROM Tbl_Entrega_Activos WITH (NOLOCK)
        WHERE Id_Entrega = @Id_Entrega;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro esa entrega no existe.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta completada.';
    END

    -- acción no reconocida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO