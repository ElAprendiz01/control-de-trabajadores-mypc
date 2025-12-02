USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_DATOS_PERSONALES
(
    @Id_Persona INT = NULL,
    @Genero INT = NULL,
    @Primer_Nombre NVARCHAR(50) = NULL,
    @Segundo_Nombre NVARCHAR(50) = NULL,
    @Primer_Apellido NVARCHAR(50) = NULL,
    @Segundo_Apellido NVARCHAR(50) = NULL,
    @Fecha_Nacimiento DATE = NULL,
    @Tipo_DNI INT = NULL,
    @DNI VARCHAR(20) = NULL,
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

    -- AGREGAR DATOS PERSONALES
    IF(@Accion = 1)
    BEGIN
        IF @Primer_Nombre IS NULL OR LTRIM(RTRIM(@Primer_Nombre)) = '' 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Primer_Nombre no puede ser nulo o vacío.';
        END
        ELSE IF @Primer_Apellido IS NULL OR LTRIM(RTRIM(@Primer_Apellido)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Primer_Apellido no puede ser nulo o vacío.';
        END
        ELSE IF @DNI IS NULL OR LTRIM(RTRIM(@DNI)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro DNI no puede ser nulo o vacío.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_INSERTAR_DATOS_PERSONALES;
            BEGIN TRY
                INSERT INTO Tbl_Datos_Personales (Genero, Primer_Nombre, Segundo_Nombre, Primer_Apellido, Segundo_Apellido, Fecha_Nacimiento, Tipo_DNI, DNI, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Genero, @Primer_Nombre, @Segundo_Nombre, @Primer_Apellido, @Segundo_Apellido, @Fecha_Nacimiento, @Tipo_DNI, @DNI, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN TRX_INSERTAR_DATOS_PERSONALES;
                SET @O_Numero = 0;
                SET @O_Msg = 'Datos personales insertados correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_INSERTAR_DATOS_PERSONALES;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_DATOS_PERSONALES - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR DATOS PERSONALES
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Persona IS NULL OR @Id_Persona = 0  
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Persona no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_ACTUALIZAR_DATOS_PERSONALES;
            BEGIN TRY
                UPDATE Tbl_Datos_Personales
                SET
                    Genero = COALESCE(@Genero, Genero),
                    Primer_Nombre = COALESCE(@Primer_Nombre, Primer_Nombre),
                    Segundo_Nombre = COALESCE(@Segundo_Nombre, Segundo_Nombre),
                    Primer_Apellido = COALESCE(@Primer_Apellido, Primer_Apellido),
                    Segundo_Apellido = COALESCE(@Segundo_Apellido, Segundo_Apellido),
                    Fecha_Nacimiento = COALESCE(@Fecha_Nacimiento, Fecha_Nacimiento),
                    Tipo_DNI = COALESCE(@Tipo_DNI, Tipo_DNI),
                    DNI = COALESCE(@DNI, DNI),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Persona = @Id_Persona;

                COMMIT TRAN TRX_ACTUALIZAR_DATOS_PERSONALES;
                SET @O_Numero = 0;
                SET @O_Msg = 'Datos personales actualizados correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_ACTUALIZAR_DATOS_PERSONALES;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_DATOS_PERSONALES - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR DATOS PERSONALES
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Datos_Personales WITH (NOLOCK)
        WHERE (@Id_Persona IS NULL OR Id_Persona = @Id_Persona)
        ORDER BY Id_Persona DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR DATOS POR NOMBRE
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Primer_Nombre IS NULL OR LTRIM(RTRIM(@Primer_Nombre)) = ''  
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Primer_Nombre no puede ser nulo o vacío.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Datos_Personales WITH (NOLOCK)
            WHERE Primer_Nombre LIKE '%' + @Primer_Nombre + '%'
            ORDER BY Id_Persona DESC;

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