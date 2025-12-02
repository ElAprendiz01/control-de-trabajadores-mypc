USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_GESTION_PERSONAL
(
    @Id_Gestion INT = NULL,
    @Id_Persona INT = NULL,
    @Fecha_Ingreso DATE = NULL,
    @Dias_Vacaciones DECIMAL(10,2) = NULL,
    @Permisos NVARCHAR(200) = NULL,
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

    -- INSERTAR GESTIÓN PERSONAL
    IF(@Accion = 1)
    BEGIN
        IF @Id_Persona IS NULL OR @Fecha_Ingreso IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Los campos Id_Persona y Fecha_Ingreso son obligatorios.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_GESTION;
            BEGIN TRY
                INSERT INTO Tbl_Gestion_Personal (Id_Persona, Fecha_Ingreso, Dias_Vacaciones, Permisos, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Id_Persona, @Fecha_Ingreso, @Dias_Vacaciones, @Permisos, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Gestión de personal insertada correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_GESTION_PERSONAL - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR GESTIÓN PERSONAL
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Gestion IS NULL OR @Id_Gestion = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Gestion no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_GESTION;
            BEGIN TRY
                UPDATE Tbl_Gestion_Personal
                SET
                    Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                    Fecha_Ingreso = COALESCE(@Fecha_Ingreso, Fecha_Ingreso),
                    Dias_Vacaciones = COALESCE(@Dias_Vacaciones, Dias_Vacaciones),
                    Permisos = COALESCE(@Permisos, Permisos),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Gestion = @Id_Gestion;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Gestión de personal actualizada correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_GESTION_PERSONAL - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR GESTIONES
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Gestion_Personal WITH (NOLOCK)
        WHERE (@Id_Gestion IS NULL OR Id_Gestion = @Id_Gestion)
        ORDER BY Id_Gestion DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR PERMISOS
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Permisos IS NULL OR LTRIM(RTRIM(@Permisos)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar una palabra clave en Permisos para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Gestion_Personal WITH (NOLOCK)
            WHERE Permisos LIKE '%' + @Permisos + '%'
            ORDER BY Id_Gestion DESC;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta realizada correctamente.';
        END
    END

    -- ACCIÓN NO VÁLIDA
    ELSE
    BEGIN
        SET @O_Numero = -1;
        SET @O_Msg = 'Opción no válida.';
    END
END;
GO
