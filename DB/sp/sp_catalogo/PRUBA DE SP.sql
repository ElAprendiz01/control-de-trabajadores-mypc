-- DECLARAR VARIABLES DE SALIDA
DECLARE @O_Numero INT;
DECLARE @O_Msg NVARCHAR(255);

-- PRUEBA 1: INSERTAR UN NUEVO CATÁLOGO
EXEC SP_CATALOGO 
    @Id_Tipo_Catalogo = 2,
    @Nombre = 'CORREO',
    @Id_Creador = 1,
    @Id_Modificador = 1,
    @Activo = 1,
    @Accion = 1,
    @O_Numero = @O_Numero OUTPUT,
    @O_Msg = @O_Msg OUTPUT;
PRINT CONCAT('Resultado: ', @O_Numero, ' - ', @O_Msg);

-- PRUEBA 2: ACTUALIZAR UN CATÁLOGO EXISTENTE
--DECLARE @O_Numero INT;
--DECLARE @O_Msg NVARCHAR(255);
EXEC SP_CATALOGO 
    @Id_Catalogo = 2, 
    @Nombre = 'PERSONAL',
    @Id_Modificador = 2,
    @Activo = 0,
    @Accion = 2,
    @O_Numero = @O_Numero OUTPUT,
    @O_Msg = @O_Msg OUTPUT;

-- PRUEBA 3: LISTAR TODOS LOS CATÁLOGOS
EXEC SP_CATALOGO 
    @Accion = 3

-- PRUEBA 4: FILTRAR CATÁLOGOS POR NOMBRE
EXEC SP_CATALOGO 
    @Nombre = 'PERSONAL',
    @Accion = 4