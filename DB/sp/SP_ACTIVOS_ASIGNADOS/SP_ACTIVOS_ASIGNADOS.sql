USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_ACTIVOS_ASIGNADOS
(
    @Id_ActivoAsignado INT = NULL,
    @Id_Persona INT = NULL,
    @Tipo_Activo INT = NULL,
    @Descripcion NVARCHAR(100) = NULL,
    @Codigo_Interno NVARCHAR(50) = NULL,
    @Fecha_Asignacion DATE = NULL,
    @Fecha_Devolucion DATE = NULL,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Id_Estado INT = NULL,
    @Accion INT,
    @O_Numero INT = NULL OUTPUT,
    @O_Msg NVARCHAR(255) = NULL OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERTAR ACTIVO ASIGNADO
    IF (@Accion = 1)
    BEGIN
        IF @Id_Persona IS NULL OR @Tipo_Activo IS NULL OR @Descripcion IS NULL OR LTRIM(RTRIM(@Descripcion)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Los campos Id_Persona, Tipo_Activo y Descripcion son obligatorios.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_INSERTAR_ACTIVO;
            BEGIN TRY
                INSERT INTO Tbl_Activos_Asignados (Id_Persona, Tipo_Activo, Descripcion, Codigo_Interno, Fecha_Asignacion, Fecha_Devolucion, Fecha_Modificacion, Id_Creador, Id_Modificador, Id_Estado)
                VALUES (@Id_Persona, @Tipo_Activo, @Descripcion, @Codigo_Interno, ISNULL(@Fecha_Asignacion, GETDATE()), @Fecha_Devolucion, GETDATE(), @Id_Creador, @Id_Modificador, @Id_Estado);

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Activo asignado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_ACTIVOS_ASIGNADOS - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- ACTUALIZAR ACTIVO ASIGNADO
    ELSE IF (@Accion = 2)
    BEGIN
        IF @Id_ActivoAsignado IS NULL OR @Id_ActivoAsignado = 0
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar un Id_ActivoAsignado válido.';
        END
        ELSE
        BEGIN
            BEGIN TRAN TRX_ACTUALIZAR_ACTIVO;
            BEGIN TRY
                UPDATE Tbl_Activos_Asignados
                SET
                    Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                    Tipo_Activo = COALESCE(@Tipo_Activo, Tipo_Activo),
                    Descripcion = COALESCE(@Descripcion, Descripcion),
                    Codigo_Interno = COALESCE(@Codigo_Interno, Codigo_Interno),
                    Fecha_Asignacion = COALESCE(@Fecha_Asignacion, Fecha_Asignacion),
                    Fecha_Devolucion = COALESCE(@Fecha_Devolucion, Fecha_Devolucion),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Id_Estado = COALESCE(@Id_Estado, Id_Estado)
                WHERE Id_ActivoAsignado = @Id_ActivoAsignado;

                COMMIT TRAN;
                SET @O_Numero = 0;
                SET @O_Msg = 'Activo asignado actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_ACTIVOS_ASIGNADOS - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

    -- LISTAR ACTIVOS ASIGNADOS
    ELSE IF (@Accion = 3)
    BEGIN
        SELECT * FROM Tbl_Activos_Asignados WITH (NOLOCK)
        WHERE (@Id_ActivoAsignado IS NULL OR Id_ActivoAsignado = @Id_ActivoAsignado)
        ORDER BY Id_ActivoAsignado DESC;

        SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

    -- FILTRAR POR CÓDIGO INTERNO
    ELSE IF (@Accion = 4)
    BEGIN
        IF @Codigo_Interno IS NULL OR LTRIM(RTRIM(@Codigo_Interno)) = ''
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'Debe proporcionar un Código_Interno válido para filtrar.';
        END
        ELSE
        BEGIN
            SELECT * FROM Tbl_Activos_Asignados WITH (NOLOCK)
            WHERE Codigo_Interno LIKE '%' + @Codigo_Interno + '%'
            ORDER BY Id_ActivoAsignado DESC;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta realizada correctamente.';
        END
    END

    -- ACCIÓN NO RECONOCIDA
    ELSE
    BEGIN
        SET @O_Numero = -1;
        SET @O_Msg = 'Opción no válida.';
    END
END;
GO
