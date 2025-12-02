USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_CATALOGO
(
    @Id_Catalogo INT = NULL,
    @Id_Tipo_Catalogo INT = NULL,
    @Nombre NVARCHAR(80) = NULL,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Activo BIT = NULL,
    @Accion INT,
    @O_Numero INT = NULL OUTPUT,
    @O_Msg NVARCHAR(255) = NULL OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- AGREGAR CATALOGO
    IF(@Accion = 1)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = '' 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Nombre no puede ser nulo o vacío.';
        END
        ELSE IF @Activo IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Activo no puede ser nulo.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_INSERTAR_CATALOGO;
            BEGIN TRY
                INSERT INTO Cls_Catalogo (Id_Tipo_Catalogo, Nombre, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Activo)
                VALUES (@Id_Tipo_Catalogo, @Nombre, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Activo);

                COMMIT TRAN TRX_INSERTAR_CATALOGO;
                SET @O_Numero = 0;
                SET @O_Msg = 'Catálogo insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_INSERTAR_CATALOGO;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_CATALOGO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR CATALOGO
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Catalogo IS NULL OR @Id_Catalogo = 0  
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Catalogo no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_ACTUALIZAR_CATALOGO;
            BEGIN TRY
                UPDATE Cls_Catalogo
                SET 
                    Id_Tipo_Catalogo = COALESCE(@Id_Tipo_Catalogo, Id_Tipo_Catalogo),
                    Nombre = COALESCE(@Nombre, Nombre),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Activo = COALESCE(@Activo, Activo)
                WHERE Id_Catalogo = @Id_Catalogo;

                COMMIT TRAN TRX_ACTUALIZAR_CATALOGO;
                SET @O_Numero = 0;
                SET @O_Msg = 'Catálogo actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_ACTUALIZAR_CATALOGO;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_CATALOGO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR CATALOGOS
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Cls_Catalogo WITH (NOLOCK)
        WHERE (@Id_Catalogo IS NULL OR Id_Catalogo = @Id_Catalogo)
        ORDER BY Id_Catalogo DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR CATALOGOS POR NOMBRE
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''  
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Nombre no puede ser nulo o vacío.';
        END
        ELSE
        BEGIN
            SELECT * FROM Cls_Catalogo WITH (NOLOCK)
            WHERE Nombre LIKE '%' + @Nombre + '%'
            ORDER BY Id_Catalogo DESC;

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