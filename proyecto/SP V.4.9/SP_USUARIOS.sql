USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_USUARIOS_4_9_EXT
(
    @Id_Usuario INT = NULL,
    @Usuario NVARCHAR(50) = NULL,
    @Contrasena NVARCHAR(255) = NULL,
    @Id_Persona INT = NULL,
    @Id_Rol INT = NULL,
	@Id_Creador INT = NULL,
	@Id_Modificador INT =NULL,
    @Id_Estado INT = NULL,
    @Accion INT,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

  

    -- 1 insertar usuario
    IF @Accion = 1
    BEGIN
        -- validar claves foráneas
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Tbl_Roles WHERE Id_Rol = @Id_Rol AND Id_Estado = 1)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ese rol no es válido o está inactivo.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro ese estado está inactivo o no existe.';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM Tbl_Usuarios WHERE Usuario = @Usuario)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese nombre de usuario ya existe.';
            RETURN;
        END
		BEGIN TRAN 
		BEGIN TRY
        INSERT INTO Tbl_Usuarios (
            Usuario, Contrasena, Id_Persona, Id_Rol,
            Fecha_Creacion, Fecha_Modificacion,
            Id_Creador, Id_Modificador, Id_Estado
        )
        VALUES (
            @Usuario, @Contrasena, @Id_Persona, @Id_Rol,
            GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado
        );
		COMMIT;
			

        SET @O_Numero = 0;
        SET @O_Msg = 'usuario creado correctamente.';
    
	END TRY 
	BEGIN CATCH 
	ROLLBACK;
		   SET @O_Numero = ERROR_NUMBER();
   SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
  END CATCH
  END

	

    -- 2 actualizar usuario
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Usuario IS NULL OR @Id_Usuario = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro pasá el Id_Usuario.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Tbl_Usuarios WHERE Id_Usuario = @Id_Usuario)
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro ese usuario no existe.';
            RETURN;
        END

        IF @Id_Persona IS NOT NULL AND NOT EXISTS (
            SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END

        IF @Id_Rol IS NOT NULL AND NOT EXISTS (
            SELECT 1 FROM Tbl_Roles WHERE Id_Rol = @Id_Rol AND Id_Estado = 1)
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro ese rol no es válido o está inactivo.';
            RETURN;
        END

        IF @Id_Estado IS NOT NULL AND NOT EXISTS (
            SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese estado no es válido.';
            RETURN;
        END
		BEGIN TRAN
		BEGIN TRY
        UPDATE Tbl_Usuarios
        SET
            Usuario = COALESCE(@Usuario, Usuario),
            Contrasena = COALESCE(@Contrasena, Contrasena),
            Id_Persona = COALESCE(@Id_Persona, Id_Persona),
            Id_Rol = COALESCE(@Id_Rol, Id_Rol),
            Fecha_Modificacion = GETDATE(),
            Id_Modificador = @Id_Modificador,
            Id_Estado = COALESCE(@Id_Estado, Id_Estado)
        WHERE Id_Usuario = @Id_Usuario;
		COMMIT;
        SET @O_Numero = 0;
        SET @O_Msg = 'usuario actualizado.';
    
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
        SELECT U.*, R.Nombre AS Rol
        FROM Tbl_Usuarios U
        JOIN Tbl_Roles R ON U.Id_Rol = R.Id_Rol
        ORDER BY U.Id_Usuario ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro no hay usuarios registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'usuarios listados.';
    END

    -- 4 buscar por nombre
    ELSE IF @Accion = 4
    BEGIN
        IF @Usuario IS NULL
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro pasá el nombre de usuario.';
            RETURN;
        END

        SELECT U.*, R.Nombre AS Rol
        FROM Tbl_Usuarios U
        JOIN Tbl_Roles R ON U.Id_Rol = R.Id_Rol
        WHERE U.Usuario LIKE '%' + @Usuario + '%'
        ORDER BY U.Id_Usuario ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -112;
            SET @O_Msg = 'bro no se encontraron usuarios con ese nombre.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'usuarios filtrados por nombre.';
    END

    -- 5 búsqueda exacta
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_Usuario IS NULL OR @Id_Usuario = 0
        BEGIN
            SET @O_Numero = -113;
            SET @O_Msg = 'bro necesito el Id_Usuario.';
            RETURN;
        END

        SELECT U.*, R.Nombre AS Rol
        FROM Tbl_Usuarios U
        JOIN Tbl_Roles R ON U.Id_Rol = R.Id_Rol
        WHERE U.Id_Usuario = @Id_Usuario;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -114;
            SET @O_Msg = 'bro ese usuario no existe.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta lista.';
    END
	-- 6 login usuario
ELSE IF @Accion = 6
BEGIN
    IF @Usuario IS NULL OR @Contrasena IS NULL
    BEGIN
        SET @O_Numero = -115;
        SET @O_Msg = 'bro pasá el usuario y la contraseña.';
        RETURN;
    END

    SELECT U.Id_Usuario, U.Usuario, U.Id_Rol, R.Nombre AS Rol
    FROM Tbl_Usuarios U
    INNER JOIN Tbl_Roles R ON U.Id_Rol = R.Id_Rol
    WHERE U.Usuario = @Usuario AND U.Contrasena = @Contrasena
      AND U.Id_Estado = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        SET @O_Numero = -116;
        SET @O_Msg = 'bro credenciales incorrectas o usuario inactivo.';
        RETURN;
    END

    SET @O_Numero = 0;
    SET @O_Msg = 'usuario autenticado.';
END
-- 7 cambiar contraseña
ELSE IF @Accion = 7
BEGIN
    IF @Id_Usuario IS NULL OR @Id_Usuario = 0 OR @Contrasena IS NULL
    BEGIN
        SET @O_Numero = -117;
        SET @O_Msg = 'bro necesitás el Id del usuario y la nueva contraseña.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Tbl_Usuarios WHERE Id_Usuario = @Id_Usuario)
    BEGIN
        SET @O_Numero = -118;
        SET @O_Msg = 'bro ese usuario no existe.';
        RETURN;
    END

    BEGIN TRAN
    BEGIN TRY
        UPDATE Tbl_Usuarios
        SET
            Contrasena = @Contrasena,
            Fecha_Modificacion = GETDATE(),
            Id_Modificador = @Id_Modificador
        WHERE Id_Usuario = @Id_Usuario;

        COMMIT;
        SET @O_Numero = 0;
        SET @O_Msg = 'contraseña actualizada exitosamente.';
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @O_Numero = ERROR_NUMBER();
        SET @O_Msg = CONCAT('error al cambiar la contraseña: ', ERROR_MESSAGE());
    END CATCH
END

    -- acción inválida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO