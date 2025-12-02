use Registro_De_Empleado_MyPC;

-- insertar a estado 

DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_ESTADO_4_9_EXT
    @Estado = 'Activo',
    @Activo = 1,
    @Accion = 1,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
SELECT @Out AS Codigo, @Msg AS Mensaje;

-- actualizar 
DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_ESTADO_4_9_EXT
    @Id_Estado = 1,
    @Estado = 'Activo',
    @Activo = 1,
    @Accion = 2,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
SELECT @Out AS Codigo, @Msg AS Mensaje;

--listar
DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_ESTADO_4_9_EXT
    @Accion = 3,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
SELECT @Out AS Codigo, @Msg AS Mensaje;

--filtrar por nombre 
DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_ESTADO_4_9_EXT
    @Estado = 'Activo',
    @Accion = 4,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
SELECT @Out AS Codigo, @Msg AS Mensaje;

-- filtro por id 
DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_ESTADO_4_9_EXT
    @Id_Estado = 1,
    @Accion = 5,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
SELECT @Out AS Codigo, @Msg AS Mensaje;