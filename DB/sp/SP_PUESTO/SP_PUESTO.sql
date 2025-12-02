USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_PUESTO
(
    @Id_Puesto INT = NULL,
    @Nombre NVARCHAR(50) = NULL,
    @Descripcion NVARCHAR(150) = NULL,
    @Salario DECIMAL(10,2) = NULL,
    @Id_Departamento INT = NULL,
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

    -- INSERTAR PUESTO
    IF(@Accion = 1)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = '' OR @Salario IS NULL OR @Id_Departamento IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Los campos Nombre, Salario y Id_Departamento son obligatorios.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_PUESTO;
            BEGIN TRY
                INSERT INTO Tbl_Puesto (Nombre, Descripcion, Salario, Id_Departamento, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Nombre, @Descripcion, @Salario, @Id_Departamento, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Puesto insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_PUESTO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR PUESTO
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_Puesto IS NULL OR @Id_Puesto = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Puesto no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_PUESTO;
            BEGIN TRY
                UPDATE Tbl_Puesto
                SET
                    Nombre = COALESCE(@Nombre, Nombre),
                    Descripcion = COALESCE(@Descripcion, Descripcion),
                    Salario = COALESCE(@Salario, Salario),
                    Id_Departamento = COALESCE(@Id_Departamento, Id_Departamento),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Puesto = @Id_Puesto;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Puesto actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_PUESTO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR PUESTOS
    ELSE IF(@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Puesto WITH (NOLOCK)
        WHERE (@Id_Puesto IS NULL OR Id_Puesto = @Id_Puesto)
        ORDER BY Id_Puesto DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR NOMBRE
    ELSE IF(@Accion = 4)
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar un Nombre para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Puesto WITH (NOLOCK)
            WHERE Nombre LIKE '%' + @Nombre + '%'
            ORDER BY Id_Puesto DESC;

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
