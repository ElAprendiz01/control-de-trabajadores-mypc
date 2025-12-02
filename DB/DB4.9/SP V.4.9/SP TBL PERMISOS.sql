USE Registro_De_Empleado_MyPC;
GO 

CREATE OR ALTER PROCEDURE SP_TBL_PERMISOS_4_9_EXT
(
    @Id_Permiso INT = NULL,
    @Clave NVARCHAR(50) = NULL,
    @Descripcion NVARCHAR(150) = NULL,
    @Accion INT,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Crear permiso
    IF @Accion = 1
    BEGIN
        IF EXISTS (SELECT 1 FROM Tbl_Permisos WHERE Clave = @Clave)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'Ya existe un permiso con esa clave.';
            RETURN;
        END

        INSERT INTO Tbl_Permisos (Clave, Descripcion)
        VALUES (@Clave, @Descripcion);

        SET @O_Numero = 0;
        SET @O_Msg = 'Permiso creado correctamente.';
    END

    -- Listar todos
    ELSE IF @Accion = 2
    BEGIN
        SELECT * FROM Tbl_Permisos ORDER BY Id_Permiso;
        SET @O_Numero = 0;
        SET @O_Msg = 'Listado de permisos generado.';
    END

    -- Buscar por clave exacta
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Permisos
        WHERE Clave = @Clave;

        SET @O_Numero = 0;
        SET @O_Msg = 'Permiso buscado por clave.';
    END

    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'Acción no reconocida.';
    END
END;
GO