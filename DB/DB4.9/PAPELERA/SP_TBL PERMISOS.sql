USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_PERMISOS_4_9_EXT
(
    @Id_Permiso INT = NULL,
    @Clave NVARCHAR(50) = NULL,
    @Descripcion NVARCHAR(150) = NULL,
    @Accion INT,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1 insertar permiso
    IF @Accion = 1
    BEGIN
        IF @Clave IS NULL OR LTRIM(RTRIM(@Clave)) = ''
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro la clave del permiso es requerida.';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM Tbl_Permisos WHERE Clave = @Clave)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ya existe ese permiso.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Permisos (
                Clave, Descripcion,
                Id_Creador, Id_Modificador,
                Fecha_Creacion, Fecha_Modificacion
            )
            VALUES (
                @Clave, @Descripcion,
                @Id_Creador, @Id_Modificador,
                GETDATE(), GETDATE()
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'permiso creado correctamente.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error al crear permiso: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar permiso
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Permiso IS NULL OR @Id_Permiso = 0
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá el Id del permiso.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Tbl_Permisos WHERE Id_Permiso = @Id_Permiso)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese permiso no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Permisos
            SET
                Clave = COALESCE(@Clave, Clave),
                Descripcion = COALESCE(@Descripcion, Descripcion),
                Id_Modificador = @Id_Modificador,
                Fecha_Modificacion = GETDATE()
            WHERE Id_Permiso = @Id_Permiso;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'permiso actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error al actualizar permiso: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 listar todos
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Permisos WITH (NOLOCK)
        ORDER BY Id_Permiso;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro no hay permisos registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado de permisos completo.';
    END

    -- 4 buscar por clave
    ELSE IF @Accion = 4
    BEGIN
        IF @Clave IS NULL
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá la clave para buscar.';
            RETURN;
        END

        SELECT * FROM Tbl_Permisos WITH (NOLOCK)
        WHERE Clave LIKE '%' + @Clave + '%';

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no se encontraron permisos con esa clave.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'permisos filtrados por clave.';
    END
	-- FILTRO POR ID 
	  ELSE IF @Accion = 5
    BEGIN
        IF @Id_Permiso IS NULL OR @Id_Permiso = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro necesito el Id_Permiso.';
            RETURN;
        END

        SELECT * FROM Tbl_Permisos WITH (NOLOCK)
        WHERE Id_Permiso = @Id_Permiso;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -113;
            SET @O_Msg = 'bro ese permiso no existe.';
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