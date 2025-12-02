USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_CLS_CATALOGO_4_9_EXT
(
    @Id_Catalogo INT = NULL,
    @Id_Tipo_Catalogo INT = NULL,
    @Nombre NVARCHAR(80) = NULL,
    @Activo BIT = NULL,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Accion INT,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

  
 

    -- Validación de claves foráneas (acciones 1 y 2)
    IF @Accion IN (1, 2)
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM Cls_Tipo_Catalogo 
            WHERE Id_Tipo_Catalogo = @Id_Tipo_Catalogo AND Activo = 1
        )
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = ' Tipo de catálogo inválido o inactivo, bro verifica el tipo de catalogo';
            RETURN;
        END
    END

    -- Acción 1: Insertar catálogo
    IF @Accion = 1
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = ' El nombre del catálogo es obligatorio.';
            RETURN;
        END
		IF EXISTS (
			SELECT 1 FROM Cls_Catalogo
			WHERE Nombre = @Nombre AND Id_Tipo_Catalogo = @Id_Tipo_Catalogo
		)
		BEGIN
			SET @O_Numero = -108;
			SET @O_Msg = ' Ya existe un catálogo con ese nombre para el tipo especificado.';
			RETURN;
		END

        IF @Activo IS NULL
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = ' Se requiere valor de activo (1/0) o true / false .';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Cls_Catalogo (
                Id_Tipo_Catalogo, Nombre,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Activo
            )
            VALUES (
                @Id_Tipo_Catalogo, @Nombre,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Activo
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'Catálogo registrado exitosamente.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT(' Error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- Acción 2: Actualizar catálogo
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Catalogo IS NULL OR @Id_Catalogo = 0
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'Id_Catalogo requerido para actualización.';
            RETURN;
        END
		IF NOT EXISTS (
			SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Id_Catalogo
		)
		BEGIN
			SET @O_Numero = -107;
			SET @O_Msg = ' El ID del catálogo no existe.';
			RETURN;
		END
		

        BEGIN TRAN
        BEGIN TRY
            UPDATE Cls_Catalogo
            SET
                Id_Tipo_Catalogo = COALESCE(@Id_Tipo_Catalogo, Id_Tipo_Catalogo),
                Nombre = COALESCE(@Nombre, Nombre),
                Activo = COALESCE(@Activo, Activo),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador
            WHERE Id_Catalogo = @Id_Catalogo;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = ' Catálogo actualizado correctamente.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT(' Error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- Acción 3: Listar todos
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Cls_Catalogo WITH (NOLOCK)
        ORDER BY Id_Catalogo ASC;

        SET @O_Numero = 0;
        SET @O_Msg = ' Catálogos listados correctamente.';
    END

    -- Acción 4: Filtro por nombre
    ELSE IF @Accion = 4
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = ' Nombre requerido para filtro.';
        END
		IF NOT EXISTS (
			SELECT 1 FROM Cls_Catalogo WHERE Nombre = @Nombre
		)
		BEGIN
			SET @O_Numero = -107;
			SET @O_Msg = ' El nombre del catálogo no existe.';
			RETURN;
		END
        ELSE
        BEGIN
           SELECT * FROM Cls_Catalogo WITH (NOLOCK)
			WHERE Nombre LIKE '%' + @Nombre + '%'
			ORDER BY Id_Catalogo ASC;
			-- con la variable interna verifico que exista el nombre 
			IF @@ROWCOUNT = 0
			BEGIN
				SET @O_Numero = -106;
				SET @O_Msg = 'No se encontraron catálogos con ese nombre.';
				RETURN;
			END

			SET @O_Numero = 0;
			SET @O_Msg = 'Resultados filtrados por nombre.';
        END
    END

    -- Acción 5: Filtro exacto por ID
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_Catalogo IS NULL OR @Id_Catalogo = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = ' Id_Catalogo requerido para búsqueda exacta.';
        END
		IF NOT EXISTS (
			SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Id_Catalogo
		)
		BEGIN
			SET @O_Numero = -107;
			SET @O_Msg = ' El ID del catálogo no existe.';
			RETURN;
		END
        ELSE
        BEGIN
            SELECT * FROM Cls_Catalogo WITH (NOLOCK)
            WHERE Id_Catalogo = @Id_Catalogo;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta por ID completada.';
        END
    END

    -- Acción no válida
    ELSE
    BEGIN
        SET @O_Numero = -999;
        SET @O_Msg = ' Acción no reconocida.';
    END
END;
GO