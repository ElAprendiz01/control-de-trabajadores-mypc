USE Registro_De_Empleado_MyPC;
GO

-- 1 insertar ítem y descontar stock
DECLARE @Out1 INT, @Msg1 NVARCHAR(255);
EXEC SP_TBL_ENTREGA_ACTIVOS_ITEM_4_9_EXT
    @Id_Entrega = 1,
    @Id_Inventario = 4,
    @Cantidad = 5,
    @Accion = 1,
    @O_Numero = @Out1 OUTPUT,
    @O_Msg = @Msg1 OUTPUT;
SELECT @Out1 AS Codigo, @Msg1 AS Mensaje;

-- 2 consulta de ítems por entrega
DECLARE @Out2 INT, @Msg2 NVARCHAR(255);
EXEC SP_TBL_ENTREGA_ACTIVOS_ITEM_4_9_EXT
    @Id_Entrega = 1,
    @Accion = 2,
    @O_Numero = @Out2 OUTPUT,
    @O_Msg = @Msg2 OUTPUT;
SELECT @Out2 AS Codigo, @Msg2 AS Mensaje;

-- 3 consulta exacta por ítem
DECLARE @Out3 INT, @Msg3 NVARCHAR(255);
EXEC SP_TBL_ENTREGA_ACTIVOS_ITEM_4_9_EXT
    @Id_Item = 1,
    @Accion = 3,
    @O_Numero = @Out3 OUTPUT,
    @O_Msg = @Msg3 OUTPUT;
SELECT @Out3 AS Codigo, @Msg3 AS Mensaje;