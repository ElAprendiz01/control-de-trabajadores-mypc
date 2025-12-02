USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_DATOS_PERSONALES_4_9_EXT
(
    @Id_Persona INT = NULL,
    @Genero INT = NULL,
    @Primer_Nombre NVARCHAR(50) = NULL,
    @Segundo_Nombre NVARCHAR(50) = NULL,
    @Primer_Apellido NVARCHAR(50) = NULL,
    @Segundo_Apellido NVARCHAR(50) = NULL,
    @Fecha_Nacimiento DATE = NULL,
    @Tipo_DNI INT = NULL,
    @DNI VARCHAR(20) = NULL,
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


    -- validar género activo
    IF @Accion IN (1, 2)
    BEGIN
        -- FK género válido
        IF NOT EXISTS (SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Genero AND Activo = 1)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese género no existe o está inactivo.';
            RETURN;
        END

        -- FK tipo DNI válido
        IF NOT EXISTS (SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Tipo_DNI AND Activo = 1)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro el tipo de documento no existe.';
            RETURN;
        END

        -- FK estado válido
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro el estado no es válido o está inactivo.';
            RETURN;
        END
    END

    -- 1 insertar
    IF @Accion = 1
    BEGIN
        -- primer nombre obligatorio
        IF @Primer_Nombre IS NULL OR LTRIM(RTRIM(@Primer_Nombre)) = ''
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro escribí al menos el primer nombre.';
            RETURN;
        END

        -- primer apellido obligatorio
        IF @Primer_Apellido IS NULL OR LTRIM(RTRIM(@Primer_Apellido)) = ''
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro falta el primer apellido.';
            RETURN;
        END

        -- DNI obligatorio
        IF @DNI IS NULL OR LTRIM(RTRIM(@DNI)) = ''
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro tenés que ingresar un documento.';
            RETURN;
        END

        -- evitar duplicado de DNI
        IF EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE DNI = @DNI)
        BEGIN
            SET @O_Numero = -114;
            SET @O_Msg = 'bro ya hay alguien registrado con ese documento.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Datos_Personales (
                Genero, Primer_Nombre, Segundo_Nombre, Primer_Apellido, Segundo_Apellido,
                Fecha_Nacimiento, Tipo_DNI, DNI,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Genero, @Primer_Nombre, @Segundo_Nombre, @Primer_Apellido, @Segundo_Apellido,
                @Fecha_Nacimiento, @Tipo_DNI, @DNI,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'registro insertado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar
    ELSE IF @Accion = 2
    BEGIN
        -- id obligatorio para update
        IF @Id_Persona IS NULL OR @Id_Persona = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro pasame el id de la persona.';
            RETURN;
        END

        -- validar existencia del id
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro ese id no existe.';
            RETURN;
        END

        -- evitar DNI duplicado en otro
        IF EXISTS (
            SELECT 1 FROM Tbl_Datos_Personales
            WHERE DNI = @DNI AND Id_Persona != @Id_Persona
        )
        BEGIN
            SET @O_Numero = -115;
            SET @O_Msg = 'bro ese DNI ya está asignado a otra persona.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Datos_Personales
            SET
                Genero = COALESCE(@Genero, Genero),
                Primer_Nombre = COALESCE(@Primer_Nombre, Primer_Nombre),
                Segundo_Nombre = COALESCE(@Segundo_Nombre, Segundo_Nombre),
                Primer_Apellido = COALESCE(@Primer_Apellido, Primer_Apellido),
                Segundo_Apellido = COALESCE(@Segundo_Apellido, Segundo_Apellido),
                Fecha_Nacimiento = COALESCE(@Fecha_Nacimiento, Fecha_Nacimiento),
                Tipo_DNI = COALESCE(@Tipo_DNI, Tipo_DNI),
                DNI = COALESCE(@DNI, DNI),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Persona = @Id_Persona;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'registro actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 listar
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Datos_Personales WITH (NOLOCK)
        WHERE (@Id_Persona IS NULL OR Id_Persona = @Id_Persona)
        ORDER BY Id_Persona DESC;

        -- sin resultados
        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro no hay coincidencias en el listado.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'todo ok bro, consulta general lista.';
    END

    -- 4 filtro por nombre
    ELSE IF @Accion = 4
    BEGIN
        -- nombre requerido
        IF @Primer_Nombre IS NULL OR LTRIM(RTRIM(@Primer_Nombre)) = ''
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro pasá el nombre para buscar.';
            RETURN;
        END

        SELECT * FROM Tbl_Datos_Personales WITH (NOLOCK)
        WHERE Primer_Nombre LIKE '%' + @Primer_Nombre + '%'
        ORDER BY Id_Persona DESC;

        -- nombre no encontrado
        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro no encontré a nadie con ese nombre.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'busqueda completada.';
    END

    -- 5 buscar exacto
    ELSE IF @Accion = 5
    BEGIN
        -- id requerido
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

        SELECT * FROM Tbl_Datos_Personales WITH (NOLOCK)
        WHERE Id_Persona = @Id_Persona;

        -- id no encontrado
        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -113;
            SET @O_Msg = 'bro ese id no existe en la tabla.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'consulta exacta realizada.';
    END

       -- acción inválida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = 'acción no reconocida.';
    END
END;
GO
