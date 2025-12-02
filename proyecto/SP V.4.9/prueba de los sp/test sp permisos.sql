USE Registro_De_Empleado_MyPC;
GO

-- 1
DECLARE @Out1 INT, @Msg1 NVARCHAR(255);
EXEC SP_TBL_GESTION_PERSONAL_4_9_EXT
    @Id_Persona = 1,
    @Fecha_Ingreso = '2023-01-15',
    @Dias_Vacaciones = 12.5,
    @Permisos = 'vacaciones programadas ',
    @Id_Estado = 1,
    @Accion = 1,
    @O_Numero = @Out1 OUTPUT,
    @O_Msg = @Msg1 OUTPUT;
SELECT @Out1 AS Codigo, @Msg1 AS Mensaje;

-- 2
DECLARE @Out2 INT, @Msg2 NVARCHAR(255);
EXEC SP_TBL_GESTION_PERSONAL_4_9_EXT
    @Id_Gestion = 1,
    @Dias_Vacaciones = 15.0,
    @Permisos = 'subsidio',
    @Id_Persona = 1,
	 @Id_Estado = 1,
    @Accion = 2,
    @O_Numero = @Out2 OUTPUT,
    @O_Msg = @Msg2 OUTPUT;
SELECT @Out2 AS Codigo, @Msg2 AS Mensaje;

-- 3
DECLARE @Out3 INT, @Msg3 NVARCHAR(255);
EXEC SP_TBL_GESTION_PERSONAL_4_9_EXT
    @Accion = 3,
    @O_Numero = @Out3 OUTPUT,
    @O_Msg = @Msg3 OUTPUT;
SELECT @Out3 AS Codigo, @Msg3 AS Mensaje;

-- 4 - filtrado por persona
DECLARE @Out4 INT, @Msg4 NVARCHAR(255);
EXEC SP_TBL_GESTION_PERSONAL_4_9_EXT
    @Id_Persona = 1,
    @Accion = 4,
    @O_Numero = @Out4 OUTPUT,
    @O_Msg = @Msg4 OUTPUT;
SELECT @Out4 AS Codigo, @Msg4 AS Mensaje;

-- 5
DECLARE @Out5 INT, @Msg5 NVARCHAR(255);
EXEC SP_TBL_GESTION_PERSONAL_4_9_EXT
    @Id_Gestion = 1,
    @Accion = 5,
    @O_Numero = @Out5 OUTPUT,
    @O_Msg = @Msg5 OUTPUT;
SELECT @Out5 AS Codigo, @Msg5 AS Mensaje;