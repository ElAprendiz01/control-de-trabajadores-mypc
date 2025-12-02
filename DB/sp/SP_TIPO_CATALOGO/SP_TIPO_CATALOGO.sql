USE Registro_De_Empleado_MyPC
GO 

CREATE OR ALTER  PROCEDURE  SP_TIPO_CATALOGO 
(
	@Id_tipo_catalogo INT = NULL,
    @Nombre_tipo_catalogo NVARCHAR(30) = NULL,
    @Id_Creador INT = NULL,
    @Id_Modificador INT = NULL,
    @Activo BIT = NULL,
    @Accion INT,
    @O_Numero INT = NULL OUTPUT,
    @O_Msg NVARCHAR(255) = NULL OUTPUT


)
AS 
	BEGIN 
	SET NOCOUNT ON;
	   -- AGREGAR TIPO CATALOG
    IF(@Accion = 1)
    BEGIN
        IF @Nombre_tipo_catalogo IS NULL OR LTRIM(RTRIM(@Nombre_tipo_catalogo)) = '' 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro tipo de catalogo no puede ser nulo o vacío.';
        END
        ELSE IF @Activo IS NULL
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Activo no puede ser nulo.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_INSERTAR_TIPO_CATALOGO;
            BEGIN TRY
                INSERT INTO Cls_Tipo_Catalogo(Nombre, Fecha_Modificacion, Id_Creador, Id_Modificador, [Activo ] )
                VALUES (@Nombre_tipo_catalogo, GETDATE(), @Id_Creador, @Id_Modificador, @Activo);

                COMMIT TRAN TRX_INSERTAR_TIPO_CATALO;
                SET @O_Numero = 0;
                SET @O_Msg = 'TIPO DE CATALOGO insertado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_INSERTAR_TIPO_CATALOGO;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en SP_TIPO_CATALOGO - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

	 -- ACTUALIZAR  TIPO DE CATALOG 
    ELSE IF(@Accion = 2)
    BEGIN
        IF @Id_tipo_catalogo IS NULL OR @Id_tipo_catalogo = 0 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro Id_tipo_catalogo no puede ser nulo o cero.';
        END
        ELSE
        BEGIN
            BEGIN TRANSACTION TRX_ACTUALIZAR_TIPO_CATALOGO;
            BEGIN TRY
                UPDATE Cls_Tipo_Catalogo
                SET
                    Nombre = COALESCE(@Nombre_tipo_catalogo, Nombre),
                    Fecha_Modificacion = GETDATE(),
                    Id_Modificador = COALESCE(@Id_Modificador, Id_Modificador),
                    Activo = COALESCE(@Activo, Activo)
                WHERE Id_Tipo_Catalogo = @Id_tipo_catalogo;

                COMMIT TRAN TRX_ACTUALIZAR_TIPO_CATALOGO;
                SET @O_Numero = 0;
                SET @O_Msg = 'Tipo de catalog actualizado correctamente.';
            END TRY
            BEGIN CATCH
                ROLLBACK TRAN TRX_ACTUALIZAR_TIPO_CATALOGO;
                SET @O_Numero = ERROR_NUMBER();
                SET @O_Msg = CONCAT('Error en Sp_tipo_catalog - ', ERROR_PROCEDURE(), ':', ERROR_LINE(), ' - ', ERROR_MESSAGE());
            END CATCH
        END
    END

	ELSE IF(@Accion=3)
	BEGIN 
		SELECT * FROM Cls_Tipo_Catalogo WITH (NOLOCK)
		WHERE (@Id_tipo_catalogo IS NULL OR Id_Tipo_Catalogo = @Id_tipo_catalogo)
	ORDER BY Id_Tipo_Catalogo DESC;
	      SET @O_Numero = 0;
        SET @O_Msg = 'Consulta realizada correctamente.';
    END

	-- FILT
	ELSE IF(@Accion=4)
	BEGIN 
		
	 IF @Nombre_tipo_catalogo IS NULL OR LTRIM(RTRIM(@Nombre_tipo_catalogo)) = '' 
        BEGIN
            SET @O_Numero = -1;
            SET @O_Msg = 'El parámetro NOMBRE DE CATALOGO no puede ser nulo o vacío.';
        END
        ELSE
        BEGIN
            SELECT * FROM Cls_Tipo_Catalogo WITH (NOLOCK)
            WHERE Nombre LIKE '%' + @Nombre_tipo_catalogo + '%'
            ORDER BY Id_Tipo_Catalogo DESC;

            SET @O_Numero = 0;
            SET @O_Msg = 'Consulta realizada correctamente.';
        END
    END

    -- OPCIÓN NO VÁLIDA
    ELSE
    BEGIN 
        SET @O_Numero = -1;
        SET @O_Msg = 'Opción no disponible.';
    END
END;
GO

