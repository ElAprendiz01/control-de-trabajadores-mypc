USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_ROLES
(
    @Id_Rol INT = NULL,
    @Nombre NVARCHAR(50) = NULL,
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

    -- INSERTAR ROL
    IF (@Accion = 1)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El campo Nombre es obligatorio.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_ROL;
            BEGIN TRY
                INSERT INTO Tbl_Roles (Nombre, Fecha_creación, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Nombre, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Rol insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_ROLES - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR ROL
    ELSE IF (@Accion = 2)
    BEGIN
        IF @Id_Rol IS NULL OR @Id_Rol = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Rol no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_ROL;
            BEGIN TRY
                UPDATE Tbl_Roles
                SET
                    Nombre = COALESCE(@Nombre, Nombre),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Rol = @Id_Rol;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Rol actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_ROLES - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR ROLES
    ELSE IF (@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Roles WITH (NOLOCK)
        WHERE (@Id_Rol IS NULL OR Id_Rol = @Id_Rol)
        ORDER BY Id_Rol DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR NOMBRE
    ELSE IF (@Accion = 4)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar un Nombre para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Roles WITH (NOLOCK)
            WHERE Nombre LIKE '%' + @Nombre + '%'
            ORDER BY Id_Rol DESC;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta realizada correctamente.';
        END
    END

    -- ACCIÓN NO RECONOCIDA
    ELSE
    BEGIN
        SET @O_Numero = -1;
        SET @O_Msg = 'Opción no válida.';
    END
END;
GO
