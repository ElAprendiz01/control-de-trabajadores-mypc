USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_PROVEEDORES_4_9_EXT
(
    @Id_Proveedor INT = NULL,
    @Id_Persona INT = NULL,
    @Id_Contacto INT = NULL,
    @Id_Direccion INT = NULL,
    @RUC NVARCHAR(20) = NULL,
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

    -- validaciones de claves foráneas
    IF @Accion IN (1, 2)
    BEGIN
        -- persona existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Datos_Personales WHERE Id_Persona = @Id_Persona)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese Id_Persona no existe.';
            RETURN;
        END

        -- contacto existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Contacto WHERE Id_Contacto = @Id_Contacto)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro ese contacto no es válido.';
            RETURN;
        END

        -- dirección existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Direcciones WHERE Id_Direccion = @Id_Direccion)
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro esa dirección no existe.';
            RETURN;
        END

        -- estado activo
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese estado no existe o está inactivo.';
            RETURN;
        END
    END

    -- 1 insertar proveedor
    IF @Accion = 1
    BEGIN
        -- ruc obligatorio
        IF @RUC IS NULL OR LTRIM(RTRIM(@RUC)) = ''
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro escribí el RUC del proveedor.';
            RETURN;
        END

        -- evitar RUC duplicado
        IF EXISTS (SELECT 1 FROM Tbl_Proveedores WHERE RUC = @RUC)
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro ese RUC ya está registrado.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Proveedores (
                Id_Persona, Id_Contacto, Id_Direccion, RUC,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Id_Persona, @Id_Contacto, @Id_Direccion, @RUC,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'proveedor registrado.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar proveedor
    ELSE IF @Accion = 2
    BEGIN
        -- id proveedor obligatorio
        IF @Id_Proveedor IS NULL OR @Id_Proveedor = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá el Id_Proveedor.';
            RETURN;
        END

        -- proveedor no existe
        IF NOT EXISTS (SELECT 1 FROM Tbl_Proveedores WHERE Id_Proveedor = @Id_Proveedor)
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro ese proveedor no existe.';
            RETURN;
        END

        -- RUC duplicado en otro
        IF EXISTS (
            SELECT 1 FROM Tbl_Proveedores
            WHERE RUC = @RUC AND Id_Proveedor != @Id_Proveedor
        )
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro ese RUC ya está asignado a otro.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Proveedores
            SET
                Id_Persona = COALESCE(@Id_Persona, Id_Persona),
                Id_Contacto = COALESCE(@Id_Contacto, Id_Contacto),
                Id_Direccion = COALESCE(@Id_Direccion, Id_Direccion),
                RUC = COALESCE(@RUC, RUC),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Proveedor = @Id_Proveedor;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'proveedor actualizado.';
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
        SELECT * FROM Tbl_Proveedores WITH (NOLOCK)
        ORDER BY Id_Proveedor ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro no hay proveedores registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado general de proveedores.';
    END

    -- 4 filtrar por RUC
    ELSE IF @Accion = 4
    BEGIN
        -- ruc requerido
        IF @RUC IS NULL OR LTRIM(RTRIM(@RUC)) = ''
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro pasá un RUC para filtrar.';
            RETURN;
        END
			   IF NOT EXISTS (SELECT 1 FROM Tbl_Proveedores WHERE RUC = @RUC )
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro el RUC  no es válido o está inactivo.';
            RETURN;
        END

        SELECT * FROM Tbl_Proveedores WITH (NOLOCK)
        WHERE RUC LIKE '%' + @RUC + '%'
        ORDER BY Id_Proveedor DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -112;
            SET @O_Msg = 'bro no hay coincidencias con ese RUC.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'resultado filtrado por RUC.';
    END

    -- 5 búsqueda exacta por ID
    ELSE IF @Accion = 5
    BEGIN
        -- id requerido
        IF @Id_Proveedor IS NULL OR @Id_Proveedor = 0
        BEGIN
            SET @O_Numero = -113;
            SET @O_Msg = 'bro necesito el Id_Proveedor.';
            RETURN;
        END
			   IF NOT EXISTS (SELECT 1 FROM Tbl_Proveedores WHERE Id_Proveedor = @Id_Proveedor )
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro ID proveedor   no es válido o está inactivo.';
            RETURN;
        END

        SELECT * FROM Tbl_Proveedores WITH (NOLOCK)
        WHERE Id_Proveedor = @Id_Proveedor;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -114;
            SET @O_Msg = 'bro ese proveedor no existe.';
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