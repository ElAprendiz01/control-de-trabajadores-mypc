USE Registro_De_Empleado_MyPC;
GO

-- 1
DECLARE @Out1 INT, @Msg1 NVARCHAR(255);
EXEC SP_CLS_CATALOGO_4_9_EXT
    @Id_Tipo_Catalogo = 5,
    @Nombre = 'HP ',
    @Activo = 1,
    @Accion = 1,
    @O_Numero = @Out1 OUTPUT,
    @O_Msg = @Msg1 OUTPUT;
SELECT @Out1 AS Codigo, @Msg1 AS Mensaje;

-- 2
DECLARE @Out2 INT, @Msg2 NVARCHAR(255);
EXEC SP_CLS_CATALOGO_4_9_EXT
    @Id_Catalogo = 1,
    @Id_Tipo_Catalogo = 1,
    @Nombre = 'Pasaporte',
    @Activo = 1,
    @Accion = 2,
    @O_Numero = @Out2 OUTPUT,
    @O_Msg = @Msg2 OUTPUT;
SELECT @Out2 AS Codigo, @Msg2 AS Mensaje;

-- 3
DECLARE @Out3 INT, @Msg3 NVARCHAR(255);
EXEC SP_CLS_CATALOGO_4_9_EXT
    @Accion = 3,
    @O_Numero = @Out3 OUTPUT,
    @O_Msg = @Msg3 OUTPUT;
SELECT @Out3 AS Codigo, @Msg3 AS Mensaje;

-- 4 - filtración por nombre
DECLARE @Out4 INT, @Msg4 NVARCHAR(255);
EXEC SP_CLS_CATALOGO_4_9_EXT
    @Nombre = 'pas',
    @Accion = 4,
    @O_Numero = @Out4 OUTPUT,
    @O_Msg = @Msg4 OUTPUT;
SELECT @Out4 AS Codigo, @Msg4 AS Mensaje;

-- 5
DECLARE @Out5 INT, @Msg5 NVARCHAR(255);
EXEC SP_CLS_CATALOGO_4_9_EXT
    @Id_Catalogo = 1,
    @Accion = 5,
    @O_Numero = @Out5 OUTPUT,
    @O_Msg = @Msg5 OUTPUT;
SELECT @Out5 AS Codigo, @Msg5 AS Mensaje;