USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_PUESTO_4_9_EXT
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
    @O_Numero INT OUTPUT,
    @O_Msg NVARCHAR(255) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;


    -- claves foráneas válidas
    IF @Accion IN (1, 2)
    BEGIN
        -- validar departamento
        IF NOT EXISTS (SELECT 1 FROM Tbl_Departamento WHERE Id_Departamento = @Id_Departamento)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese Id_Departamento no existe.';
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

    -- 1 insertar puesto
    IF @Accion = 1
    BEGIN
        -- nombre obligatorio
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro pasá el nombre del puesto.';
            RETURN;
        END

        -- salario válido
        IF @Salario IS NULL OR @Salario < 0
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese salario no es válido.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Puesto (
                Nombre, Descripcion, Salario, Id_Departamento,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Nombre, @Descripcion, @Salario, @Id_Departamento,
                GETDATE(), GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'puesto registrado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar puesto
    ELSE IF @Accion = 2
    BEGIN
        -- id obligatorio
        IF @Id_Puesto IS NULL OR @Id_Puesto = 0
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro pasá el Id_Puesto.';
            RETURN;
        END

        -- validar existencia del id
        IF NOT EXISTS (SELECT 1 FROM Tbl_Puesto WHERE Id_Puesto = @Id_Puesto)
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro ese Id_Puesto no existe.';
            RETURN;
        END

        BEGIN TRAN 
        BEGIN TRY
            UPDATE Tbl_Puesto
            SET
                Nombre = COALESCE(@Nombre, Nombre),
                Descripcion = COALESCE(@Descripcion, Descripcion),
                Salario = COALESCE(@Salario, Salario),
                Id_Departamento = COALESCE(@Id_Departamento, Id_Departamento),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Puesto = @Id_Puesto;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'puesto actualizado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 3 lista general
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Puesto WITH (NOLOCK)
        ORDER BY Id_Puesto ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro no hay puestos registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'lista de puestos completa.';
    END

    -- 4 filtro por nombre
    ELSE IF @Accion = 4
    BEGIN
        -- nombre requerido
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá un nombre para filtrar.';
            RETURN;
        END
		        IF NOT EXISTS (SELECT 1 FROM Tbl_Puesto WHERE Nombre = @Nombre)
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro ese nombre no existe en la tabla.';
            RETURN;
        END

        SELECT * FROM Tbl_Puesto WITH (NOLOCK)
        WHERE Nombre LIKE '%' + @Nombre + '%'
        ORDER BY Id_Puesto ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro no hay puestos con ese nombre.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'resultado filtrado por nombre.';
    END

    -- 5 búsqueda exacta
    ELSE IF @Accion = 5
    BEGIN
        -- id requerido
        IF @Id_Puesto IS NULL OR @Id_Puesto = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro necesito el Id_Puesto.';
            RETURN;
        END
		 IF NOT EXISTS (SELECT 1 FROM Tbl_Puesto WHERE Id_Puesto = @Id_Puesto)
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro ese Id_puesto no existe en la tabla.';
            RETURN;
        END

        SELECT * FROM Tbl_Puesto WITH (NOLOCK)
        WHERE Id_Puesto = @Id_Puesto;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro ese puesto no existe.';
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