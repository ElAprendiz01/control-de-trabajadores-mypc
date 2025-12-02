USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_CONTACTO
(
    @Id_Contacto INT = NULL,
    @Id_Persona INT = NULL,
    @Tipo_Contacto INT = NULL,
    @Contacto NVARCHAR(100) = NULL,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Id_Estado INT = NULL,
    @Accion INT,
    @O_Numero INT = NULL OUTPUT,
    @O_Msg NVARCHAR(255) = NULL OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERTAR CONTACTO
    IF(@Accion = 1)
    BEGIN
        IF @Id_Persona IS NULL OR @Tipo_Contacto IS NULL OR @Contacto IS NULL OR LTRIM(RTRIM(@Contacto)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Los parámetros Id_Persona, Tipo_Contacto y Contacto son obligatorios.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_CONTACTO;
            BEGIN TRY
                INSERT INTO Tbl_Contacto (Id_Persona, Tipo_Contacto, Contacto, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Id_Persona, @Tipo_Contacto, @Contacto, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Contacto insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_CONTACTO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR CONTACTO
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Contacto IS NULL OR @Id_Contacto = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Contacto no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_CONTACTO;
            BEGIN TRY
                UPDATE Tbl_Contacto
                SET
                    Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                    Tipo_Contacto = COALESCE(@Tipo_Contacto, Tipo_Contacto),
                    Contacto = COALESCE(@Contacto, Contacto),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Contacto = @Id_Contacto;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Contacto actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_CONTACTO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR CONTACTOS
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Contacto WITH (NOLOCK)
        WHERE (@Id_Contacto IS NULL OR Id_Contacto = @Id_Contacto)
        ORDER BY Id_Contacto DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR CONTACTOS POR TIPO
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Tipo_Contacto IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar el Tipo_Contacto para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Contacto WITH (NOLOCK)
            WHERE Tipo_Contacto = @Tipo_Contacto
            ORDER BY Id_Contacto DESC;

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
