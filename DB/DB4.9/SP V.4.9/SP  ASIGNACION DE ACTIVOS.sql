USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_ACTIVOS_ASIGNADOS_4_9_EXT
(
    @Id_ActivoAsignado INT = NULL,
    @Id_Persona INT = NULL,
    @Id_Entrega INT = NULL,
    @Tipo_Activo INT = NULL,
    @Codigo_Interno NVARCHAR(50) = NULL,
    @Fecha_Devolucion DATE = NULL,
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


    -- validaciones clave (acciones 1 y 2)
    IF @Accion IN (1)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Tbl_Entrega_Activos WHERE Id_Entrega = @Id_Entrega)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro esa entrega no existe.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Tipo_Activo AND Activo = 1)
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro ese tipo de activo no es válido.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese estado está inactivo o no existe.';
            RETURN;
        END
    END

    -- 1 insertar asignación
    IF @Accion = 1
    BEGIN
        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Activos_Asignados (
                Id_Persona, Id_Entrega, Tipo_Activo, Codigo_Interno,
                Fecha_Asignacion, Fecha_Devolucion,
                Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Id_Persona, @Id_Entrega, @Tipo_Activo, @Codigo_Interno,
                GETDATE(), NULL,
                GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'activo asignado correctamente.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

 -- acción 2: devolución con resolución automática de persona
ELSE IF @Accion = 2
BEGIN
    IF @Id_ActivoAsignado IS NULL OR @Id_ActivoAsignado = 0
    BEGIN
        SET @O_Numero = -105;
        SET @O_Msg = 'bro pasá el Id_ActivoAsignado.';
        RETURN;
    END

    -- buscar @Id_Persona si no fue enviado
    IF @Id_Persona IS NULL
    BEGIN
        SELECT TOP 1 @Id_Persona = Id_Persona
        FROM Tbl_Activos_Asignados
        WHERE Id_ActivoAsignado = @Id_ActivoAsignado;

        IF @Id_Persona IS NULL
        BEGIN
            SET @O_Numero = -114;
            SET @O_Msg = 'bro no encontré una persona relacionada con esa asignación.';
            RETURN;
        END
    END

    -- confirmar que la asignación existe
    IF NOT EXISTS (SELECT 1 FROM Tbl_Activos_Asignados WHERE Id_ActivoAsignado = @Id_ActivoAsignado)
    BEGIN
        SET @O_Numero = -106;
        SET @O_Msg = 'bro esa asignación no existe.';
        RETURN;
    END

    UPDATE Tbl_Activos_Asignados
    SET
        Fecha_Devolucion = ISNULL(@Fecha_Devolucion, GETDATE()),
        Fecha_Modificacion = GETDATE(),
        Id_Modificador = @Id_Modificador,
        Id_Estado = COALESCE(@Id_Estado, Id_Estado)
    WHERE Id_ActivoAsignado = @Id_ActivoAsignado;

    SET @O_Numero = 0;
    SET @O_Msg = 'devolución registrada correctamente.';
END

    -- 3 consulta general
    ELSE IF @Accion = 3
    BEGIN
        SELECT * FROM Tbl_Activos_Asignados WITH (NOLOCK)
        ORDER BY Id_ActivoAsignado ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no hay activos asignados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado de activos asignados.';
    END

    -- 4 buscar por persona
    ELSE IF @Accion = 4
    BEGIN
        IF @Id_Persona IS NULL OR @Id_Persona = 0
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro pasá el Id_Persona.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro esa persona no existe.';
            RETURN;
        END

        SELECT * FROM Tbl_Activos_Asignados WITH (NOLOCK)
        WHERE Id_Persona = @Id_Persona
        ORDER BY Id_ActivoAsignado DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro esa persona no tiene activos asignados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'activos filtrados por persona.';
    END

    -- 5 búsqueda exacta
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_ActivoAsignado IS NULL OR @Id_ActivoAsignado = 0
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro necesito el Id_ActivoAsignado.';
            RETURN;
        END

        SELECT * FROM Tbl_Activos_Asignados WITH (NOLOCK)
        WHERE Id_ActivoAsignado = @Id_ActivoAsignado;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -112;
            SET @O_Msg = 'bro esa asignación no existe.';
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