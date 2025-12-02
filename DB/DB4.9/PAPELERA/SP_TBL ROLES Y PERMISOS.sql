USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_ROLES_PERMISOS_4_9_EXT
(
    @Id_Rol INT = NULL,
    @Id_Permiso INT = NULL,
    @Accion INT,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1 asignar permiso a rol
    IF @Accion = 1
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Tbl_Roles WHERE Id_Rol = @Id_Rol AND Id_Estado = 1)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese rol no existe o está inactivo.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Tbl_Permisos WHERE Id_Permiso = @Id_Permiso)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ese permiso no existe.';
            RETURN;
        END

        IF EXISTS (
            SELECT 1 FROM Tbl_Roles_Permisos
            WHERE Id_Rol = @Id_Rol AND Id_Permiso = @Id_Permiso
        )
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro ese permiso ya está asignado a ese rol.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Roles_Permisos (Id_Rol, Id_Permiso)
            VALUES (@Id_Rol, @Id_Permiso);

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'permiso asignado correctamente.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error al asignar permiso: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 revocar permiso de rol
    ELSE IF @Accion = 2
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM Tbl_Roles_Permisos
            WHERE Id_Rol = @Id_Rol AND Id_Permiso = @Id_Permiso
        )
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese permiso no está asignado a ese rol.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            DELETE FROM Tbl_Roles_Permisos
            WHERE Id_Rol = @Id_Rol AND Id_Permiso = @Id_Permiso;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'permiso revocado del rol.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error al revocar permiso: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 consultar todos los permisos de un rol
    ELSE IF @Accion = 3
    BEGIN
        SELECT P.Id_Permiso, P.Clave, P.Descripcion
        FROM Tbl_Permisos P
        INNER JOIN Tbl_Roles_Permisos RP ON RP.Id_Permiso = P.Id_Permiso
        WHERE RP.Id_Rol = @Id_Rol
        ORDER BY P.Clave ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro ese rol no tiene permisos asignados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'permisos del rol listados.';
    END

    -- acción inválida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO