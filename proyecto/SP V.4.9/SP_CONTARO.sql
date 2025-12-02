USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_CONTRATO_4_9_EXT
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
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;


    -- validar claves foráneas activas
    IF @Accion IN (1, 2)
    BEGIN
        -- persona existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese Id_Persona no existe.';
            RETURN;
        END

        -- puesto existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Puesto WHERE Id_Puesto = @Id_Puesto)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ese Id_Puesto no existe.';
            RETURN;
        END

        -- tipo de contrato válido
        IF NOT EXISTS (SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Tipo_Contrato AND Activo = 1)
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro el tipo de contrato no es válido.';
            RETURN;
        END

        -- estado válido
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese estado no es válido.';
            RETURN;
        END
    END

    -- 1 insertar contrato
    IF @Accion = 1
    BEGIN
        -- fecha obligatoria
        IF @Fecha_Inicio IS NULL
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro la fecha de inicio es obligatoria.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Contrato (
                Id_Persona, Id_Puesto, Tipo_Contrato, Fecha_Inicio, Fecha_Fin,
                Fecha_Creacion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Id_Persona, @Id_Puesto, @Tipo_Contrato, @Fecha_Inicio, @Fecha_Fin,
                GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'contrato registrado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar contrato
    ELSE IF @Accion = 2
    BEGIN
        -- id obligatorio
        IF @Id_Contrato IS NULL OR @Id_Contrato = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá el Id_Contrato.';
            RETURN;
        END

        -- id no existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Contrato WHERE Id_Contrato = @Id_Contrato)
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese contrato no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Contrato
            SET
                Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                Id_Puesto = COALESCE(@Id_Puesto, Id_Puesto),
                Tipo_Contrato = COALESCE(@Tipo_Contrato, Tipo_Contrato),
                Fecha_Inicio = COALESCE(@Fecha_Inicio, Fecha_Inicio),
                Fecha_Fin = COALESCE(@Fecha_Fin, Fecha_Fin),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Contrato = @Id_Contrato;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'contrato actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 filtrar por persona
    ELSE IF @Accion = 3
    BEGIN
     

        SELECT * FROM Tbl_Contrato WITH (NOLOCK)
        ORDER BY Id_Contrato DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro no hay contratos.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'contratos listado correctamente.';
    END

    -- 4 filtrado por id contrato 
    ELSE IF @Accion = 4
    BEGIN
	   IF @Id_Contrato IS NULL OR @Id_Contrato = 0
        BEGIN
            SET @O_Numero = -112;
            SET @O_Msg = 'bro necesito el id para buscar exacto.';
            RETURN;
        END
	      IF NOT EXISTS (SELECT 1 FROM Tbl_Contrato WHERE Id_Contrato = @Id_Contrato )
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese ID no es válido.';
            RETURN;
        END
        SELECT * FROM Tbl_Contrato WITH (NOLOCK)
       where Id_Contrato =@Id_Contrato;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro no hay contratos registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'lista de contratos completa.';
    END

    -- 5 búsqueda POR ID PERSONA 
    ELSE IF @Accion = 5
    BEGIN
     IF @Id_Persona IS NULL OR @Id_Persona = 0
        BEGIN
            SET @O_Numero = -112;
            SET @O_Msg = 'bro necesito el id para buscar exacto.';
            RETURN;
        END
		   IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona )
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro ID PERSONA  no es válido o está inactivo.';
            RETURN;
        END

        SELECT * FROM Tbl_Contrato WITH (NOLOCK)
        WHERE Id_Persona = @Id_Persona;

        -- id no encontrado
        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -113;
            SET @O_Msg = 'bro ese id no existe en la tabla.';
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