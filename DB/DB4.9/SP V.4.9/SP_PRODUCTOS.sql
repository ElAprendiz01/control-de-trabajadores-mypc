USE Registro_De_Empleado_MyPC;
GO

CREATE OR ALTER PROCEDURE SP_TBL_PRODUCTO_4_9_EXT
(
    @Id_Producto INT = NULL,
    @Id_Proveedor INT = NULL,
    @Detalle NVARCHAR(255) = NULL,
    @Codigo_Producto NVARCHAR(50) = NULL,
    @Id_Marca INT = NULL,
    @Id_Tipo_Producto INT = NULL,
    @Cantidad_Inicial INT = 0,
	@fecha_vence date = null,
    @Fecha_Ingreso DATE = NULL,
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
        IF NOT EXISTS (SELECT 1 FROM Tbl_Proveedores WHERE Id_Proveedor = @Id_Proveedor)
        BEGIN
            SET @O_Numero = -101;
            SET @O_Msg = 'bro ese proveedor no existe.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Id_Marca AND Activo = 1)
        BEGIN
            SET @O_Numero = -102;
            SET @O_Msg = 'bro esa marca no es válida.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Cls_Catalogo WHERE Id_Catalogo = @Id_Tipo_Producto AND Activo = 1)
        BEGIN
            SET @O_Numero = -103;
            SET @O_Msg = 'bro el tipo de producto no es válido.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Cls_Estado WHERE Id_Estado = @Id_Estado AND Activo = 1)
        BEGIN
            SET @O_Numero = -104;
            SET @O_Msg = 'bro ese estado está inactivo o no existe.';
            RETURN;
        END
    END

    -- 1 insertar producto y su inventario
    IF @Accion = 1
    BEGIN
        IF @Detalle IS NULL OR LTRIM(RTRIM(@Detalle)) = ''
        BEGIN
            SET @O_Numero = -105;
            SET @O_Msg = 'bro pasá el detalle del producto.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            INSERT INTO Tbl_Producto (
                Id_Proveedor, Detalle, Codigo_Producto,
                Id_Marca, Id_Tipo_Producto,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @Id_Proveedor, @Detalle, @Codigo_Producto,
                @Id_Marca, @Id_Tipo_Producto,
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );

            DECLARE @NuevoId INT = SCOPE_IDENTITY();

            INSERT INTO Tbl_Inventario (
                Id_Producto, Cantidad, Fecha_Vencimiento, Fecha_Ingreso,
                Fecha_Creacion, Fecha_Modificacion,
                Id_Creador, Id_Modificador, Id_Estado
            )
            VALUES (
                @NuevoId, @Cantidad_Inicial, @fecha_vence, ISNULL(@Fecha_Ingreso, GETDATE()),
                GETDATE(), GETDATE(),
                @Id_Creador, @Id_Modificador, @Id_Estado
            );
		

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'producto e inventario registrados.';
        END TRY
        BEGIN CATCH
            ROLLBACK;
            SET @O_Numero = ERROR_NUMBER();
            SET @O_Msg = CONCAT('error: ', ERROR_MESSAGE());
        END CATCH
    END

    -- 2 actualizar producto
    ELSE IF @Accion = 2
    BEGIN
        IF @Id_Producto IS NULL OR @Id_Producto = 0
        BEGIN
            SET @O_Numero = -106;
            SET @O_Msg = 'bro pasá el Id_Producto.';
            RETURN;
        END
        IF NOT EXISTS (SELECT 1 FROM Tbl_Producto WHERE Id_Producto = @Id_Producto)
        BEGIN
            SET @O_Numero = -110;
            SET @O_Msg = 'bro ese producto no existe.';
            RETURN;
        END

        BEGIN TRAN
        BEGIN TRY
            UPDATE Tbl_Producto
            SET
                Id_Proveedor = COALESCE(@Id_Proveedor, Id_Proveedor),
                Detalle = COALESCE(@Detalle, Detalle),
                Codigo_Producto = COALESCE(@Codigo_Producto, Codigo_Producto),
                Id_Marca = COALESCE(@Id_Marca, Id_Marca),
                Id_Tipo_Producto = COALESCE(@Id_Tipo_Producto, Id_Tipo_Producto),
                Fecha_Modificacion = GETDATE(),
                Id_Modificador = @Id_Modificador,
                Id_Estado = COALESCE(@Id_Estado, Id_Estado)
            WHERE Id_Producto = @Id_Producto;

            COMMIT;
            SET @O_Numero = 0;
            SET @O_Msg = 'producto actualizado.';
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
        SELECT * FROM Tbl_Producto WITH (NOLOCK)
        ORDER BY Id_Producto ASC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -111;
            SET @O_Msg = 'bro no hay productos registrados.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'listado general de productos.';
    END

    -- 4 filtrar por proveedor
    ELSE IF @Accion = 4
    BEGIN
        IF @Id_Proveedor IS NULL OR @Id_Proveedor = 0
        BEGIN
            SET @O_Numero = -107;
            SET @O_Msg = 'bro pasá el Id_Proveedor.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Tbl_Proveedores WHERE Id_Proveedor = @Id_Proveedor)
        BEGIN
            SET @O_Numero = -108;
            SET @O_Msg = 'bro ese proveedor no existe.';
            RETURN;
        END

        SELECT * FROM Tbl_Producto WITH (NOLOCK)
        WHERE Id_Proveedor = @Id_Proveedor
        ORDER BY Id_Producto DESC;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -112;
            SET @O_Msg = 'bro no encontré productos de ese proveedor.';
            RETURN;
        END

        SET @O_Numero = 0;
        SET @O_Msg = 'productos filtrados por proveedor.';
    END

    -- 5 consulta exacta
    ELSE IF @Accion = 5
    BEGIN
        IF @Id_Producto IS NULL OR @Id_Producto = 0
        BEGIN
            SET @O_Numero = -109;
            SET @O_Msg = 'bro necesito el Id_Producto.';
            RETURN;
        END

        SELECT * FROM Tbl_Producto WITH (NOLOCK)
        WHERE Id_Producto = @Id_Producto;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @O_Numero = -113;
            SET @O_Msg = 'bro ese producto no existe.';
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