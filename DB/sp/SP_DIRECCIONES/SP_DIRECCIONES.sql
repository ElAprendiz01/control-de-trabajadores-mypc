USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_DIRECCIONES
(
    @Id_Direccion INT = NULL,
    @Id_Persona INT = NULL,
    @Calle NVARCHAR(100) = NULL,
    @Ciudad NVARCHAR(50) = NULL,
    @Codigo_Postal NVARCHAR(10) = NULL,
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

    -- INSERTAR DIRECCIÓN
    IF(@Accion = 1)
    BEGIN
        IF @Id_Persona IS NULL OR @Calle IS NULL OR LTRIM(RTRIM(@Calle)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Los parámetros Id_Persona y Calle son obligatorios.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_DIRECCION;
            BEGIN TRY
                INSERT INTO Tbl_Direcciones (Id_Persona, Calle, Ciudad, Codigo_Postal, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Id_Persona, @Calle, @Ciudad, @Codigo_Postal, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Dirección insertada correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_DIRECCIONES - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR DIRECCIÓN
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Direccion IS NULL OR @Id_Direccion = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Direccion no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_DIRECCION;
            BEGIN TRY
                UPDATE Tbl_Direcciones
                SET
                    Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                    Calle = COALESCE(@Calle, Calle),
                    Ciudad = COALESCE(@Ciudad, Ciudad),
                    Codigo_Postal = COALESCE(@Codigo_Postal, Codigo_Postal),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Direccion = @Id_Direccion;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Dirección actualizada correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_DIRECCIONES - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR DIRECCIONES
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Direcciones WITH (NOLOCK)
        WHERE (@Id_Direccion IS NULL OR Id_Direccion = @Id_Direccion)
        ORDER BY Id_Direccion DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR CIUDAD
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Ciudad IS NULL OR LTRIM(RTRIM(@Ciudad)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar la Ciudad para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Direcciones WITH (NOLOCK)
            WHERE Ciudad LIKE '%' + @Ciudad + '%'
            ORDER BY Id_Direccion DESC;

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
