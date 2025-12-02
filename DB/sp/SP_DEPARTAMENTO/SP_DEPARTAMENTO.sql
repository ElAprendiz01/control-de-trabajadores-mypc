USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_DEPARTAMENTO
(
    @Id_Departamento INT = NULL,
    @Nombre NVARCHAR(50) = NULL,
    @Descripcion VARCHAR(80) = NULL,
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

    -- INSERTAR DEPARTAMENTO
    IF(@Accion = 1)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El campo Nombre no puede ser nulo o vacío.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_DEPARTAMENTO;
            BEGIN TRY
                INSERT INTO Tbl_Departamento (Nombre, Descripcion, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Nombre, @Descripcion, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Departamento insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_DEPARTAMENTO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR DEPARTAMENTO
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Departamento IS NULL OR @Id_Departamento = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Departamento no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_DEPARTAMENTO;
            BEGIN TRY
                UPDATE Tbl_Departamento
                SET
                    Nombre = COALESCE(@Nombre, Nombre),
                    Descripcion = COALESCE(@Descripcion, Descripcion),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Departamento = @Id_Departamento;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Departamento actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_DEPARTAMENTO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR DEPARTAMENTOS
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Departamento WITH (NOLOCK)
        WHERE (@Id_Departamento IS NULL OR Id_Departamento = @Id_Departamento)
        ORDER BY Id_Departamento DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR NOMBRE
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar el Nombre para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Departamento WITH (NOLOCK)
            WHERE Nombre LIKE '%' + @Nombre + '%'
            ORDER BY Id_Departamento DESC;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta realizada correctamente.';
        END
    END

    -- OPCIÓN NO VÁLIDA
    ELSE
    BEGIN
        SET @O_Numero = -1;
        SET @O_Msg = 'Opción no válida.';
    END
END;
GO
