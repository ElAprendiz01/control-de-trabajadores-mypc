CREATE OR ALTER PROCEDURE SP_TBL_ROLES_PERMISOS_4_9_EXT
(
    @Id_Rol INT = NULL,
    @Id_Permiso INT = NULL,
    @Accion INT, -- 1=Asignar, 2=Revocar, 3=Consultar por rol
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Asignar permiso al rol
    IF @Accion = 1
    BEGIN
        IF EXISTS (
            SELECT 1 FROM Tbl_Roles_Permisos
            WHERE Id_Rol = @Id_Rol AND Id_Permiso = @Id_Permiso
        )
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'Ese permiso ya está asignado al rol.';
            RETURN;
        END

        INSERT INTO Tbl_Roles_Permisos (Id_Rol, Id_Permiso)
        VALUES (@Id_Rol, @Id_Permiso);

        SET @O_Numero = 0;
        SET @O_Msg = 'Permiso asignado correctamente.';
    END

    -- Revocar permiso al rol
    ELSE IF @Accion = 2
    BEGIN
        DELETE FROM Tbl_Roles_Permisos
        WHERE Id_Rol = @Id_Rol AND Id_Permiso = @Id_Permiso;

        SET @O_Numero = 0;
        SET @O_Msg = 'Permiso revocado del rol.';
    END

    -- Consultar todos los permisos de un rol
    ELSE IF @Accion = 3
    BEGIN
        SELECT P.Id_Permiso, P.Clave, P.Descripcion
        FROM Tbl_Permisos P
        INNER JOIN Tbl_Roles_Permisos RP ON P.Id_Permiso = RP.Id_Permiso
        WHERE RP.Id_Rol = @Id_Rol;

        SET @O_Numero = 0;
        SET @O_Msg = 'Permisos asignados al rol.';
    END

    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'Acción no reconocida.';
    END
END;
GO