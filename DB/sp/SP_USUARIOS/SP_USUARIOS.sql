USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_USUARIOS
(
    @Id_Usuario INT = NULL,
    @Usuario NVARCHAR(50) = NULL,
    @Contrasena NVARCHAR(255) = NULL,
    @Id_Persona INT = NULL,
    @Id_Rol INT = NULL,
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

    -- INSERTAR USUARIO
    IF (@Accion = 1)
    BEGIN
        IF @Usuario IS NULL OR @Contrasena IS NULL OR @Id_Persona IS NULL OR @Id_Rol IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Los campos Usuario, Contrasena, Id_Persona e Id_Rol son obligatorios.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_USUARIO;
            BEGIN TRY
                INSERT INTO Tbl_Usuarios (Usuario, Contrasena, Id_Persona, Id_Rol, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Usuario, @Contrasena, @Id_Persona, @Id_Rol, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Usuario creado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_USUARIOS - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR USUARIO
    ELSE IF (@Accion = 2)
    BEGIN
        IF @Id_Usuario IS NULL OR @Id_Usuario = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar un Id_Usuario válido.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_USUARIO;
            BEGIN TRY
                UPDATE Tbl_Usuarios
                SET
                    Usuario = COALESCE(@Usuario, Usuario),
                    Contrasena = COALESCE(@Contrasena, Contrasena),
                    Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                    Id_Rol = COALESCE(@Id_Rol, Id_Rol),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Usuario = @Id_Usuario;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Usuario actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_USUARIOS - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR USUARIOS
    ELSE IF (@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Usuarios WITH (NOLOCK)
        WHERE (@Id_Usuario IS NULL OR Id_Usuario = @Id_Usuario)
        ORDER BY Id_Usuario DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR NOMBRE DE USUARIO
    ELSE IF (@Accion = 4)
    BEGIN
        IF @Usuario IS NULL OR LTRIM(RTRIM(@Usuario)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar el nombre de usuario para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Usuarios WITH (NOLOCK)
            WHERE Usuario LIKE '%' + @Usuario + '%'
            ORDER BY Id_Usuario DESC;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta realizada correctamente.';
        END
    END

    -- ACCIÓN DESCONOCIDA
    ELSE
    BEGIN
        SET @O_Numero = -1;
        SET @O_Msg = 'Acción no válida.';
    END
END;
GO
