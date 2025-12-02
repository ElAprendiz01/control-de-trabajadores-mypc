-- DECLARAR VARIABLES DE SALIDA
DECLARE @O_Numero INT;
DECLARE @O_Msg NVARCHAR(255);

-- PRUEBA 1: INSERTAR NUEVOS DATOS PERSONALES
EXEC SP_DATOS_PERSONALES 
    @Genero = 2,
    @Primer_Nombre = 'SALA',
    @Segundo_Nombre = 'peDRO',
    @Primer_Apellido = 'Pérez',
    @Segundo_Apellido = 'Gómez',
    @Fecha_Nacimiento = '1990-05-15',
    @Tipo_DNI = 2,
    @DNI = 'ABC123456',
    @Id_Creador = 1,
    @Id_Modificador = 1,
    @Id_Estado = 2,
    @Accion = 1,
    @O_Numero = @O_Numero OUTPUT,
    @O_Msg = @O_Msg OUTPUT;

-- PRUEBA 2: ACTUALIZAR DATOS PERSONALES 
--DECLARE @O_Numero INT;
--DECLARE @O_Msg NVARCHAR(255);
EXEC SP_DATOS_PERSONALES 
    @Id_Persona = 2,
    @Primer_Nombre = 'mAYCOL',
    @Segundo_Nombre = 'SALATIEL',
    @Primer_Apellido = 'Pérez',
    @Segundo_Apellido = 'Ramírez',
    @Fecha_Nacimiento = '1990-05-15',
    @Tipo_DNI = 2,
    @DNI = 'XYZ987654',
    @Id_Modificador = 2,
    @Id_Estado = 2,
    @Accion = 2

-- PRUEBA 3: LISTAR DATOS PERSONALES
EXEC SP_DATOS_PERSONALES 
    @Accion = 3

-- PRUEBA 4: FILTRAR DATOS PERSONALES POR NOMBRE
EXEC SP_DATOS_PERSONALES 
    @Primer_Nombre = 'mAYCOL',
    @Accion = 4