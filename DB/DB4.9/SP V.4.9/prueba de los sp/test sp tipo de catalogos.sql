USE Registro_De_Empleado_MyPC;
GO


DECLARE @Out INT, @Msg NVARCHAR(255);

-- 1️ Insertar nuevo tipo de catálogo
EXEC SP_CLS_TIPO_CATALOGO_4_9_EXT
    @Nombre = 'Marcas de productos ',
    @Activo = 1,
    @Accion = 1,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
PRINT 'Acción 1 - Insertar';
SELECT @Out AS Codigo, @Msg AS Mensaje;

-- 2️ Actualizar el nombre 

DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_TIPO_CATALOGO_4_9_EXT
    @Id_Tipo_Catalogo = 1,
    @Nombre = 'Tipo de DNI',
    @Activo = 1,
    @Accion = 2,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
PRINT 'Acción 2 - Actualizar';
SELECT @Out AS Codigo, @Msg AS Mensaje;

-- 3️ Listar todos
DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_TIPO_CATALOGO_4_9_EXT
    @Accion = 3,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
PRINT 'Acción 3 - Consulta general';
SELECT @Out AS Codigo, @Msg AS Mensaje;

-- 4️ Filtrar por nombre 

DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_TIPO_CATALOGO_4_9_EXT
    @Nombre = 'dni',
    @Accion = 4,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
PRINT 'Acción 4 - Filtrar por nombre';
SELECT @Out AS Codigo, @Msg AS Mensaje;

-- 5️ Consulta exacta por ID

DECLARE @Out INT, @Msg NVARCHAR(255);
EXEC SP_CLS_TIPO_CATALOGO_4_9_EXT
    @Id_Tipo_Catalogo = 1,
    @Accion = 5,
    @O_Numero = @Out OUTPUT,
    @O_Msg = @Msg OUTPUT;
PRINT 'Acción 5 - Consulta por ID';
SELECT @Out AS Codigo, @Msg AS Mensaje;