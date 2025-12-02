USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_DEPARTAMENTO_4_9_EXT
(
    @Id_Departamento INT = NULL,
    @Nombre NVARCHAR(50) = NULL,
    @Descripcion VARCHAR(80) = NULL,
    @Id_Estado INT = NULL,
    @Accion INT,
	@Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;


    -- estado válido
    IF @Accion IN (1, 2)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese estado no existe o está inactivo.';
            RETURN;
        END
    END

    -- 1 insertar departamento
    IF @Accion = 1
    BEGIN
        -- nombre obligatorio
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro pasá el nombre del departamento.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Departamento (
                Nombre, Descripcion,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Nombre, @Descripcion,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'departamento registrado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar departamento
    ELSE IF @Accion = 2
    BEGIN
        -- id requerido
        IF @Id_Departamento IS NULL OR @Id_Departamento = 0
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá el Id_Departamento.';
            RETURN;
        END

        -- existencia del ID
        IF NOT EXISTS (SELECT 1 FROM Tbl_Departamento WHERE Id_Departamento = @Id_Departamento)
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro ese Id_Departamento no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Departamento
            SET
                Nombre = COALESCE(@Nombre, Nombre),
                Descripcion = COALESCE(@Descripcion, Descripcion),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Departamento = @Id_Departamento;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'departamento actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 consulta general
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Departamento WITH (NOLOCK)
        ORDER BY Id_Departamento ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no hay departamentos registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'lista completa de departamentos.';
    END

    -- 4 filtrar por nombre
    ELSE IF @Accion = 4
    BEGIN
        -- nombre requerido
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro mandame un nombre para filtrar.';
            RETURN;
        END

        SELECT * FROM Tbl_Departamento WITH (NOLOCK)
        WHERE Nombre LIKE '%' + @Nombre + '%'
        ORDER BY Id_Departamento ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro no hay departamentos con ese nombre.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'resultado filtrado por nombre.';
    END

    -- 5 buscar exacto por id
    ELSE IF @Accion = 5
    BEGIN
        -- id requerido
        IF @Id_Departamento IS NULL OR @Id_Departamento = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro necesito el Id_Departamento.';
            RETURN;
        END

        SELECT * FROM Tbl_Departamento WITH (NOLOCK)
        WHERE Id_Departamento = @Id_Departamento;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese departamento no existe.';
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