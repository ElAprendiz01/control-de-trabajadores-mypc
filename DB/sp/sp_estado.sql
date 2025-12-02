USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_ESTADOS
(
    @Id_Estado INT = NULL,
    @Estado NVARCHAR(30) = NULL,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Activo BIT = NULL,
    @Accion INT,
    @O_Numero INT = NULL OUTPUT,
    @O_Msg NVARCHAR(255) = NULL OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- AGREGAR ESTADO
    IF(@Accion = 1)
    BEGIN
        IF @Estado IS NULL OR LTRIM(RTRIM(@Estado)) = '' 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Estado no puede ser nulo o vacío.';
        END
        ELSE IF @Activo IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Activo no puede ser nulo.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_INSERTAR_ESTADO;
            BEGIN TRY
                INSERT INTO Cls_Estado (Estado, Fecha_Modificacion, Id_Creador, Id_Modificador, Activo)
                VALUES (@Estado, GETDATE(), @Id_Creador, @Id_Modificador, @Activo);

                COMMIT TRAN TRX_INSERTAR_ESTADO;
                SET @O_Numero = 0;
                SET @O_Msg = 'Estado insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_INSERTAR_ESTADO;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_ESTADOS - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR ESTADO
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Estado IS NULL OR @Id_Estado = 0 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Estado no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_ACTUALIZAR_ESTADO;
            BEGIN TRY
                UPDATE Cls_Estado
                SET
                    Estado = COALESCE(@Estado, Estado),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Activo = COALESCE(@Activo, Activo)
                WHERE Id_Estado = @Id_Estado;

                COMMIT TRAN TRX_ACTUALIZAR_ESTADO;
                SET @O_Numero = 0;
                SET @O_Msg = 'Estado actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_ACTUALIZAR_ESTADO;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_ESTADOS - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR ESTADOS
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Cls_Estado WITH (NOLOCK)
        WHERE (@Id_Estado IS NULL OR Id_Estado = @Id_Estado)
        ORDER BY Id_Estado DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR ESTADOS POR NOMBRE
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Estado IS NULL OR LTRIM(RTRIM(@Estado)) = '' 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Estado no puede ser nulo o vacío.';
        END
        ELSE
        BEGIN
            SELECT * FROM Cls_Estado WITH (NOLOCK)
            WHERE Estado LIKE '%' + @Estado + '%'
            ORDER BY Id_Estado DESC;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta realizada correctamente.';
        END
    END

    -- OPCIÓN NO VÁLIDA
    ELSE
    BEGIN 
        SET @O_Numero = -1;
        SET @O_Msg = 'Opción no disponible.';
    END
END;
GO