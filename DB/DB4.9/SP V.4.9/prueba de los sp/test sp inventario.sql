USE Registro_De_Empleado_MyPC;
GO

-- 1 consulta general
DECLARE @Out1 INT, @Msg1 NVARCHAR(255);
EXEC SP_TBL_INVENTARIO_4_9_EXT
    @Accion = 1,
    @O_Numero = @Out1 OUTPUT,
    @O_Msg = @Msg1 OUTPUT;
SELECT @Out1 AS Codigo, @Msg1 AS Mensaje;

-- 2 filtrar por producto
DECLARE @Out2 INT, @Msg2 NVARCHAR(255);
EXEC SP_TBL_INVENTARIO_4_9_EXT
    @Id_Producto = 1,
    @Accion = 2,
    @O_Numero = @Out2 OUTPUT,
    @O_Msg = @Msg2 OUTPUT;
SELECT @Out2 AS Codigo, @Msg2 AS Mensaje;

-- 3 consulta exacta por ID
DECLARE @Out3 INT, @Msg3 NVARCHAR(255);
EXEC SP_TBL_INVENTARIO_4_9_EXT
    @Id_Inventario = 1,
    @Accion = 3,
    @O_Numero = @Out3 OUTPUT,
    @O_Msg = @Msg3 OUTPUT;
SELECT @Out3 AS Codigo, @Msg3 AS Mensaje;