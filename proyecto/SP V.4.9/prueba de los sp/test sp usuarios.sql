USE Registro_De_Empleado_MyPC;
GO

-- 1 insertar usuario nuevo
DECLARE @Out1 INT, @Msg1 NVARCHAR(255);
EXEC SP_TBL_USUARIOS_4_9_EXT
    @Usuario = 'admin',
    @Contrasena = '89hoh',
    @Id_Persona = 1,
    @Id_Rol = 1,
    @Id_Estado = 1,
    @Accion = 1,
    @O_Numero = @Out1 OUTPUT,
    @O_Msg = @Msg1 OUTPUT;
SELECT @Out1 AS Codigo, @Msg1 AS Mensaje;

-- 2 actualizar usuario
DECLARE @Out2 INT, @Msg2 NVARCHAR(255);
EXEC SP_TBL_USUARIOS_4_9_EXT
    @Id_Usuario = 1,
    @Contrasena = 'nuevaClaveSegura',
    @Accion = 2,
    @O_Numero = @Out2 OUTPUT,
    @O_Msg = @Msg2 OUTPUT;
SELECT @Out2 AS Codigo, @Msg2 AS Mensaje;

-- 3 listado general
DECLARE @Out3 INT, @Msg3 NVARCHAR(255);
EXEC SP_TBL_USUARIOS_4_9_EXT
    @Accion = 3,
    @O_Numero = @Out3 OUTPUT,
    @O_Msg = @Msg3 OUTPUT;
SELECT @Out3 AS Codigo, @Msg3 AS Mensaje;

-- 4 filtro por nombre de usuario
DECLARE @Out4 INT, @Msg4 NVARCHAR(255);
EXEC SP_TBL_USUARIOS_4_9_EXT
    @Usuario = 'admin',
    @Accion = 4,
    @O_Numero = @Out4 OUTPUT,
    @O_Msg = @Msg4 OUTPUT;
SELECT @Out4 AS Codigo, @Msg4 AS Mensaje;

-- 5 búsqueda exacta por Id_Usuario
DECLARE @Out5 INT, @Msg5 NVARCHAR(255);
EXEC SP_TBL_USUARIOS_4_9_EXT
    @Id_Usuario = 1,
    @Accion = 5,
    @O_Numero = @Out5 OUTPUT,
    @O_Msg = @Msg5 OUTPUT;
SELECT @Out5 AS Codigo, @Msg5 AS Mensaje;