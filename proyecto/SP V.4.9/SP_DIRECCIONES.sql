USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_DIRECCIONES_4_9_EXT
(
    @Id_Direccion INT = NULL,
    @Id_Persona INT = NULL,
    @Calle NVARCHAR(100) = NULL,
    @Ciudad NVARCHAR(50) = NULL,
    @Codigo_Postal NVARCHAR(10) = NULL,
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

    -- validaciones de claves foráneas
    IF @Accion IN (1, 2)
    BEGIN
        -- validar persona existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END

        -- validar estado activo
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ese estado no existe o está inactivo.';
            RETURN;
        END
    END

    -- 1 insertar dirección
    IF @Accion = 1
    BEGIN
        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Direcciones (
                Id_Persona, Calle, Ciudad, Codigo_Postal,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Id_Persona, @Calle, @Ciudad, @Codigo_Postal,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'dirección registrada.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar dirección
    ELSE IF @Accion = 2
    BEGIN
        -- id requerido
        IF @Id_Direccion IS NULL OR @Id_Direccion = 0
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá el Id_Direccion.';
            RETURN;
        END

        -- validar existencia del id
        IF NOT EXISTS (SELECT 1 FROM Tbl_Direcciones WHERE Id_Direccion = @Id_Direccion)
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro esa dirección no existe.';
            RETURN;
        END
		    IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Direcciones
            SET
                Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                Calle = COALESCE(@Calle, Calle),
                Ciudad = COALESCE(@Ciudad, Ciudad),
                Codigo_Postal = COALESCE(@Codigo_Postal, Codigo_Postal),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Direccion = @Id_Direccion;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'dirección actualizada.';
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
        SELECT * FROM Tbl_Direcciones WITH (NOLOCK)
        ORDER BY Id_Direccion DESC;

        -- sin resultados
        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no hay direcciones registradas.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado de direcciones completo.';
    END

    -- 4 filtrar por persona
    ELSE IF @Accion = 4
    BEGIN
        -- id_persona requerido
        IF @Id_Persona IS NULL OR @Id_Persona = 0
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro pasá el Id_Persona.';
            RETURN;
        END
		    IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END

        SELECT * FROM Tbl_Direcciones WITH (NOLOCK)
        WHERE Id_Persona = @Id_Persona
        ORDER BY Id_Direccion DESC;

        -- sin coincidencias
        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro esa persona no tiene direcciones registradas.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'direcciones encontradas.';
    END

    -- 5 consulta exacta por id
    ELSE IF @Accion = 5
    BEGIN
        -- id_direccion requerido
        IF @Id_Direccion IS NULL OR @Id_Direccion = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro necesito el Id_Direccion.';
            RETURN;
        END
		    IF NOT EXISTS (SELECT 1 FROM Tbl_Direcciones WHERE Id_Direccion = @Id_Direccion)
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro esa dirección no existe.';
            RETURN;
        END

        SELECT * FROM Tbl_Direcciones WITH (NOLOCK)
        WHERE Id_Direccion = @Id_Direccion;

        -- id no encontrado
        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese id no existe.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta completada.';
    END

    -- acción inválida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO