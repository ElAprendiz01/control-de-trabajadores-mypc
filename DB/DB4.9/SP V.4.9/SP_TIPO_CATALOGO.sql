USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_CLS_TIPO_CATALOGO_4_9_EXT
(
    @Id_Tipo_Catalogo INT = NULL,
    @Nombre NVARCHAR(50) = NULL,
    @Activo BIT = NULL,
    @Accion INT,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
 

    -- 1 insertar
    IF @Accion = 1
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro pasá el nombre del tipo de catálogo.';
            RETURN;
        END

        IF @Activo IS NULL
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro definí si está activo con 1 o 0.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Cls_Tipo_Catalogo (
                Nombre, Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Activo
            )
            VALUES (
                @Nombre, GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Activo
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'tipo de catálogo creado correctamente.';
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
        IF @Id_Tipo_Catalogo IS NULL OR @Id_Tipo_Catalogo = 0
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá el Id del tipo de catálogo.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Cls_Tipo_Catalogo WHERE Id_Tipo_Catalogo = @Id_Tipo_Catalogo)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese tipo de catálogo no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Cls_Tipo_Catalogo
            SET
                Nombre = COALESCE(@Nombre, Nombre),
                Activo = COALESCE(@Activo, Activo),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador
            WHERE Id_Tipo_Catalogo = @Id_Tipo_Catalogo;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'tipo de catálogo actualizado.';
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
        SELECT * FROM Cls_Tipo_Catalogo WITH (NOLOCK)
        ORDER BY Id_Tipo_Catalogo ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro no hay tipos de catálogo registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado de tipos de catálogo listo.';
    END

    -- 4 filtro LIKE por nombre
    ELSE IF @Accion = 4
    BEGIN
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá un nombre para buscar.';
            RETURN;
        END

        SELECT * FROM Cls_Tipo_Catalogo WITH (NOLOCK)
        WHERE Nombre LIKE '%' + @Nombre + '%'
        ORDER BY Id_Tipo_Catalogo ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no se encontraron coincidencias con ese nombre.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'tipos de catálogo filtrados por nombre.';
    END

    -- 5 consulta exacta por ID
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_Tipo_Catalogo IS NULL OR @Id_Tipo_Catalogo = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro pasá el Id para buscarlo.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Cls_Tipo_Catalogo WHERE Id_Tipo_Catalogo = @Id_Tipo_Catalogo)
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese tipo de catálogo no existe.';
            RETURN;
        END

        SELECT * FROM Cls_Tipo_Catalogo WITH (NOLOCK)
        WHERE Id_Tipo_Catalogo = @Id_Tipo_Catalogo;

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