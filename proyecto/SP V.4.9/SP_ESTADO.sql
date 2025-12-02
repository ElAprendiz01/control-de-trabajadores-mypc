USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_CLS_ESTADO_4_9_EXT
(
    @Id_Estado INT = NULL,
    @Estado NVARCHAR(30) = NULL,
    @Activo BIT = NULL,
    @Accion INT,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validaciones comunes si querés forzar presencia
    IF (@Accion IN (1, 2)) AND (@Id_Modificador IS NULL)
    BEGIN
        SET @O_Numero = -100;
        SET @O_Msg = 'Falta Id_Modificador en la solicitud.';
        RETURN;
    END

    IF (@Accion = 1) AND (@Id_Creador IS NULL)
    BEGIN
        SET @O_Numero = -101;
        SET @O_Msg = 'Falta Id_Creador en la solicitud.';
        RETURN;
    END

    -- 1 insertar estado
    IF @Accion = 1
    BEGIN
        IF @Estado IS NULL OR LTRIM(RTRIM(@Estado)) = ''
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro el nombre del estado es requerido.';
            RETURN;
        END

        IF @Activo IS NULL
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro pasá el valor del campo Activo.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Cls_Estado (
                Estado, Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Activo
            )
            VALUES (
                @Estado, GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Activo
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'estado creado correctamente.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar estado
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Estado IS NULL OR @Id_Estado = 0
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá el Id_Estado para actualizar.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese estado no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Cls_Estado
            SET
                Estado = COALESCE(@Estado, Estado),
                Activo = COALESCE(@Activo, Activo),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador
            WHERE Id_Estado = @Id_Estado;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'estado actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 consulta general
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Cls_Estado WITH (NOLOCK)
        ORDER BY Id_Estado ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro no hay estados registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado de estados completado.';
    END

    -- 4 filtrar por nombre
    ELSE IF @Accion = 4
    BEGIN
        IF @Estado IS NULL OR LTRIM(RTRIM(@Estado)) = ''
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá el nombre del estado para filtrar.';
            RETURN;
        END

        SELECT * FROM Cls_Estado WITH (NOLOCK)
        WHERE Estado LIKE '%' + @Estado + '%'
        ORDER BY Id_Estado ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no hay estados que coincidan con ese nombre.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'filtro aplicado correctamente.';
    END

    -- 5 filtro exacto por Id_Estado
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_Estado IS NULL OR @Id_Estado = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro pasá el Id_Estado para buscarlo.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado)
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese estado no existe.';
            RETURN;
        END

        SELECT * FROM Cls_Estado WITH (NOLOCK)
        WHERE Id_Estado = @Id_Estado;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro no se encontró el estado solicitado.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta completada.';
    END

    -- acción inválida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO