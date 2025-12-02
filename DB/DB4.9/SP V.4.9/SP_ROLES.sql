	USE Registro_De_Empleado_MyPC;
	GO

	CREATE OR ALTER PROCEDURE SP_TBL_ROLES_4_9_EXT
	(
		@Id_Rol INT = NULL,
		@Nombre NVARCHAR(50) = NULL,
		@Descripción NVARCHAR(100)= NULL,
		@Id_Estado INT = NULL,
		@Accion INT,
		@Id_Creador INT = null,
		@Id_Modificador INT = null,
		@O_Numero INT OUTPUT,
		@O_Msg NVARCHAR(255) OUTPUT
	)
	AS
	BEGIN
		SET NOCOUNT ON;


		-- 1 insertar rol
		IF @Accion = 1
		BEGIN
			IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
			BEGIN
				SET @O_Numero = -101;
				SET @O_Msg = 'bro ese estado no es válido o está inactivo.';
				RETURN;
			END
		
			IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
			BEGIN
				SET @O_Numero = -102;
				SET @O_Msg = 'bro el nombre del rol es requerido.';
				RETURN;
			END

			IF EXISTS (SELECT 1 FROM Tbl_Roles WHERE Nombre = @Nombre)
			BEGIN
				SET @O_Numero = -103;
				SET @O_Msg = 'bro ese nombre de rol ya existe.';
				RETURN;
				END
			begin tran 
			begin try
			 
			INSERT INTO Tbl_Roles (
				Nombre, Descripción, Fecha_Creación, Fecha_Modificacion,
				Id_Creador, Id_Modificador, Id_Estado
			)
			VALUES (
				@Nombre, @Descripción,  GETDATE(), GETDATE(),
				@Id_Creador, @Id_Modificador, @Id_Estado
			);
			commit;
			SET @O_Numero = 0;
			SET @O_Msg = 'rol creado con éxito.';
		end try 
		begin catch 
		ROLLBACK;
		   SET @O_Numero = ERROR_NUMBER();
   SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
  END CATCH
  END


		-- 2 actualizar rol
		ELSE IF @Accion = 2
		BEGIN
			IF @Id_Rol IS NULL OR @Id_Rol = 0
			BEGIN
				SET @O_Numero = -104;
				SET @O_Msg = 'bro pasá el Id_Rol.';
				RETURN;
			END

			IF NOT EXISTS (SELECT 1 FROM Tbl_Roles WHERE Id_Rol = @Id_Rol)
			BEGIN
				SET @O_Numero = -105;
				SET @O_Msg = 'bro ese rol no existe.';
				RETURN;
			END
			
			IF @Id_Estado IS NOT NULL AND NOT EXISTS (
				SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1
			)
			BEGIN
				SET @O_Numero = -106;
				SET @O_Msg = 'bro ese estado no es válido o está inactivo.';
				RETURN;
			END
			BEGIN TRAN
			BEGIN TRY

			UPDATE Tbl_Roles
			SET
				Nombre = COALESCE(@Nombre, Nombre),
				Descripción =COALESCE (@Descripción, Descripción),
				Fecha_Modificacion = GETDATE(),
				Id_Modificador = @Id_Modificador,
				Id_Estado = COALESCE(@Id_Estado, Id_Estado)
			WHERE Id_Rol = @Id_Rol;
			COMMIT;
			SET @O_Numero = 0;
			SET @O_Msg = 'rol actualizado correctamente.';
		
		END TRY 
		BEGIN  CATCH 
		ROLLBACK;
		SET @O_Numero = 0;
		SET @O_Msg = 'ROL NO SE HA PODIDO ACTUALIZAR  .';
		END CATCH
		END

		-- 3 listado general
		ELSE IF @Accion = 3
		BEGIN
			SELECT * FROM Tbl_Roles WITH (NOLOCK)
			ORDER BY Id_Rol ASC;

			IF @@ROWCOUNT = 0
			BEGIN
				SET @O_Numero = -107;
				SET @O_Msg = 'bro no hay roles registrados.';
				RETURN;
			END

			SET @O_Numero = 0;
			SET @O_Msg = 'listado general de roles.';
		END

		-- 4 buscar por nombre (LIKE)
		ELSE IF @Accion = 4
		BEGIN
			IF @Nombre IS NULL
			BEGIN
				SET @O_Numero = -108;
				SET @O_Msg = 'bro pasá el nombre para filtrar.';
				RETURN;
			END

			SELECT * FROM Tbl_Roles WITH (NOLOCK)
			WHERE Nombre LIKE '%' + @Nombre + '%'
			ORDER BY Id_Rol DESC;

			IF @@ROWCOUNT = 0
			BEGIN
				SET @O_Numero = -109;
				SET @O_Msg = 'bro no se encontraron roles con ese nombre.';
				RETURN;
			END

			SET @O_Numero = 0;
			SET @O_Msg = 'roles filtrados por nombre.';
		END

		-- 5 búsqueda exacta
		ELSE IF @Accion = 5
		BEGIN
			IF @Id_Rol IS NULL OR @Id_Rol = 0
			BEGIN
				SET @O_Numero = -110;
				SET @O_Msg = 'bro necesito el Id_Rol.';
				RETURN;
			END

			SELECT * FROM Tbl_Roles WITH (NOLOCK)
			WHERE Id_Rol = @Id_Rol;

			IF @@ROWCOUNT = 0
			BEGIN
				SET @O_Numero = -111;
				SET @O_Msg = 'bro ese rol no existe.';
				RETURN;
			END

			SET @O_Numero = 0;
			SET @O_Msg = 'consulta exacta lista.';
		END

		-- acción inválida
		ELSE
		BEGIN
			SET @O_Numero = -999;
			SET @O_Msg = 'acción no reconocida.';
		END
	END;
GO