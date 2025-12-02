USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_GESTION_PERSONAL_4_9_EXT
(
    @Id_Gestion INT = NULL,
    @Id_Persona INT = NULL,
    @Fecha_Ingreso DATE = NULL,
    @Dias_Vacaciones DECIMAL(10,2) = NULL,
    @Permisos NVARCHAR(200) = NULL,
	@Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Id_Estado INT = NULL,
    @Accion INT,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;


    -- FK válidas
    IF @Accion IN (1, 2)
    BEGIN
        -- validar persona
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END

        -- validar estado
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ese estado no existe o está inactivo.';
            RETURN;
        END
    END

    -- 1 insertar gestión
    IF @Accion = 1
    BEGIN
        -- fecha obligatoria
        IF @Fecha_Ingreso IS NULL
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro poné la fecha de ingreso.';
            RETURN;
        END


        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Gestion_Personal (
                Id_Persona, Fecha_Ingreso, Dias_Vacaciones, Permisos,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Id_Persona, @Fecha_Ingreso, @Dias_Vacaciones, @Permisos,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'gestión registrada.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar gestión
    ELSE IF @Accion = 2
    BEGIN
        -- id requerido
        IF @Id_Gestion IS NULL OR @Id_Gestion = 0
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro pasá el Id_Gestion.';
            RETURN;
        END

        -- id no existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Gestion_Personal WHERE Id_Gestion = @Id_Gestion)
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro ese Id_Gestion no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Gestion_Personal
            SET
                Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                Fecha_Ingreso = COALESCE(@Fecha_Ingreso, Fecha_Ingreso),
                Dias_Vacaciones = COALESCE(@Dias_Vacaciones, Dias_Vacaciones),
                Permisos = COALESCE(@Permisos, Permisos),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Gestion = @Id_Gestion;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'gestión actualizada.';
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
        SELECT * FROM Tbl_Gestion_Personal WITH (NOLOCK)
        ORDER BY Id_Gestion ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro no hay registros de gestión aún.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado completo.';
    END

    -- 4 filtro por persona
    ELSE IF @Accion = 4
    BEGIN
        -- id_persona requerido
        IF @Id_Persona IS NULL OR @Id_Persona = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro pasá el Id_Persona.';
            RETURN;
        END
		  IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END


        SELECT * FROM Tbl_Gestion_Personal WITH (NOLOCK)
        WHERE Id_Persona = @Id_Persona
        ORDER BY Id_Gestion DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro esa persona no tiene registros.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'registros filtrados.';
    END

    -- 5 consulta exacta
    ELSE IF @Accion = 5
    BEGIN
        -- id requerido
        IF @Id_Gestion IS NULL OR @Id_Gestion = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro necesito el Id_Gestion.';
            RETURN;
        END
		  IF NOT EXISTS (SELECT 1 FROM Tbl_Gestion_Personal WHERE Id_Gestion = @Id_Gestion)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ID  no existe.';
            RETURN;
        END

    

        SELECT * FROM Tbl_Gestion_Personal WITH (NOLOCK)
        WHERE Id_Gestion = @Id_Gestion;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro ese registro no existe.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta lista.';
    END

    -- acción no reconocida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO