USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_CONTRATO
(
    @Id_Contrato INT = NULL,
    @Id_Persona INT = NULL,
    @Id_Puesto INT = NULL,
    @Tipo_Contrato INT = NULL,
    @Fecha_Inicio DATE = NULL,
    @Fecha_Fin DATE = NULL,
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

    -- INSERTAR CONTRATO
    IF (@Accion = 1)
    BEGIN
        IF @Id_Persona IS NULL OR @Id_Puesto IS NULL OR @Tipo_Contrato IS NULL OR @Fecha_Inicio IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Los campos Id_Persona, Id_Puesto, Tipo_Contrato y Fecha_Inicio son obligatorios.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_CONTRATO;
            BEGIN TRY
                INSERT INTO Tbl_Contrato (Id_Persona, Id_Puesto, Tipo_Contrato, Fecha_Inicio, Fecha_Fin, Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Id_Persona, @Id_Puesto, @Tipo_Contrato, @Fecha_Inicio, @Fecha_Fin, GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Contrato insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_CONTRATO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR CONTRATO
    ELSE IF (@Accion = 2)
    BEGIN
        IF @Id_Contrato IS NULL OR @Id_Contrato = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_Contrato no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_CONTRATO;
            BEGIN TRY
                UPDATE Tbl_Contrato
                SET
                    Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                    Id_Puesto = COALESCE(@Id_Puesto, Id_Puesto),
                    Tipo_Contrato = COALESCE(@Tipo_Contrato, Tipo_Contrato),
                    Fecha_Inicio = COALESCE(@Fecha_Inicio, Fecha_Inicio),
                    Fecha_Fin = COALESCE(@Fecha_Fin, Fecha_Fin),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_Contrato = @Id_Contrato;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Contrato actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_CONTRATO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR CONTRATOS
    ELSE IF (@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Contrato WITH (NOLOCK)
        WHERE (@Id_Contrato IS NULL OR Id_Contrato = @Id_Contrato)
        ORDER BY Id_Contrato DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR FECHA DE INICIO
    ELSE IF (@Accion = 4)
    BEGIN
        IF @Fecha_Inicio IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar la Fecha_Inicio para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Contrato WITH (NOLOCK)
            WHERE Fecha_Inicio = @Fecha_Inicio
            ORDER BY Id_Contrato DESC;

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
