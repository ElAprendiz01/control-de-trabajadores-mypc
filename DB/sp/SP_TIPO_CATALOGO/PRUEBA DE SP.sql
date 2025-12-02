USE Registro_De_Empleado_MyPC;
GO

DECLARE @O_Numero INT;
DECLARE @O_Msg NVARCHAR(255);

-- PRUEBA DE INSERCIÓN
EXEC SP_TIPO_CATALOGO
    @Nombre_tipo_catalogo='CONTACTO',
    @Activo = 1,
	@Id_Creador= 1,
    @Id_Modificador= 1,
    @Accion = 1,
    @O_Numero = @O_Numero OUTPUT,
    @O_Msg = @O_Msg OUTPUT;

SELECT @O_Numero AS Numero, @O_Msg AS Mensaje;
select * from Cls_Tipo_Catalogo

-- SEGUNDA PRUEBA DE INSERCIÓN
EXEC SP_ESTADOS @Accion = 1, @Estado = 'Inactivo', @Id_Creador = 1, @Id_Modificador = 1, @Activo = 1;
SELECT * FROM Cls_Estado ORDER BY Id_Estado DESC;


-- ELIMINAR TODOS LOS DATOS DE LA TABLA Cls_Estado Y RESETEAR EL IDENTIFICADOR
DELETE FROM Registro_De_Empleado_MyPC.dbo.Cls_Estado;
DBCC CHECKIDENT ('Registro_De_Empleado_MyPC.dbo.Cls_Estado', RESEED, 0);

-- CONSULTA FINAL PARA VALIDAR EL ESTADO DE LA TABLA
SELECT * FROM Cls_Estado ORDER BY Id_Estado DESC;

---------PRBAR LA ACCION NUMERO 2



-----------------PBAR LA ACCIIN NUMERO 3
EXEC SP_TIPO_CATALOGO
@Accion =3



select * from Cls_Tipo_Catalogo