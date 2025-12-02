USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_CONTACTO_4_9_EXT
(
    @Id_Contacto INT = NULL,
    @Id_Persona INT = NULL,
    @Tipo_Contacto INT = NULL,
    @Contacto NVARCHAR(100) = NULL,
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

    -- FK válidas y activas
    IF @Accion IN (1, 2)
    BEGIN
        -- persona activa
        IF NOT EXISTS (
            SELECT 1 FROM Tbl_Datos_Personales 
            WHERE Id_Persona = @Id_Persona AND Id_Estado IN (
                SELECT Id_Estado FROM Cls_Estado WHERE Activo = 1
            )
        )
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese Id_Persona no existe o está inactivo.';
            RETURN;
        END

        -- persona existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro ese Id_Persona no existe en la tabla.';
            RETURN;
        END

        -- tipo de contacto existe
        IF NOT EXISTS (SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Tipo_Contacto AND Activo = 1)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro el tipo de contacto que pusiste no existe.';
            RETURN;
        END

        -- estado válido
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro ese estado no existe o está inactivo.';
            RETURN;
        END
    END

    -- 1 insertar contacto
    IF @Accion = 1
    BEGIN
        -- contacto obligatorio
        IF @Contacto IS NULL OR LTRIM(RTRIM(@Contacto)) = ''
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro escribí un dato de contacto.';
            RETURN;
        END

        -- contacto duplicado
        IF EXISTS (SELECT 1 FROM Tbl_Contacto WHERE Contacto = @Contacto)
        BEGIN
            SET @O_Numero = -113;
            SET @O_Msg = 'bro ese contacto ya lo tiene otra persona.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Contacto (
                Id_Persona, Tipo_Contacto, Contacto,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Id_Persona, @Tipo_Contacto, @Contacto,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'contacto registrado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar contacto
    ELSE IF @Accion = 2
    BEGIN
        -- id_contacto obligatorio
        IF @Id_Contacto IS NULL OR @Id_Contacto = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro pasá el Id_Contacto.';
            RETURN;
        END

        -- contacto no existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Contacto WHERE Id_Contacto = @Id_Contacto)
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese Id_Contacto no existe.';
            RETURN;
        END

        -- contacto duplicado en otro
        IF EXISTS (
            SELECT 1 FROM Tbl_Contacto
            WHERE Contacto = @Contacto AND Id_Contacto != @Id_Contacto
        )
        BEGIN
            SET @O_Numero = -114;
            SET @O_Msg = 'bro ese dato ya lo tiene otro contacto.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Contacto
            SET
                Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                Tipo_Contacto = COALESCE(@Tipo_Contacto, Tipo_Contacto),
                Contacto = COALESCE(@Contacto, Contacto),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Contacto = @Id_Contacto;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'contacto actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

        -- 3 listar todos
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Contacto WITH (NOLOCK)
        ORDER BY Id_Contacto DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro no hay contactos registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado completo de contactos.';
    END

    -- 4 buscar por persona
    ELSE IF @Accion = 4
    BEGIN
        IF @Id_Persona IS NULL OR @Id_Persona = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá el Id_Persona.';
            RETURN;
        END

        SELECT * FROM Tbl_Contacto WITH (NOLOCK)
        WHERE Id_Persona = @Id_Persona
        ORDER BY Id_Contacto DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro no encontré contactos para esa persona.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'contactos filtrados por persona.';
    END

    -- 5 buscar exacto por id_contacto
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_Contacto IS NULL OR @Id_Contacto = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro pasá el Id_Contacto exacto.';
            RETURN;
        END

        SELECT * FROM Tbl_Contacto WITH (NOLOCK)
        WHERE Id_Contacto = @Id_Contacto;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -112;
            SET @O_Msg = 'bro ese contacto no existe.';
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