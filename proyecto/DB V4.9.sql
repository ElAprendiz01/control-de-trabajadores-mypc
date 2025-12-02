CREATE DATABASE Registro_De_Empleado_MyPC;
GO
USE Registro_De_Empleado_MyPC;
GO

-- Estados sp listo
CREATE TABLE Cls_Estado (
    Id_Estado INT PRIMARY KEY IDENTITY(1,1),
    Estado NVARCHAR(30) NOT NULL,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Activo BIT NOT NULL
);

-- Tipos de catálogo SP LISTO
CREATE TABLE Cls_Tipo_Catalogo (
    Id_Tipo_Catalogo INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Activo BIT NOT NULL
);

-- Catálogos SP LISTO
CREATE TABLE Cls_Catalogo (
    Id_Catalogo INT PRIMARY KEY IDENTITY(1,1),
    Id_Tipo_Catalogo INT REFERENCES Cls_Tipo_Catalogo(Id_Tipo_Catalogo),
    Nombre NVARCHAR(80) NOT NULL,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Activo BIT NOT NULL
);

-- Datos personales SP LISTO 
CREATE TABLE Tbl_Datos_Personales (
    Id_Persona INT PRIMARY KEY IDENTITY(1,1),
    Genero INT REFERENCES Cls_Catalogo(Id_Catalogo),
    Primer_Nombre NVARCHAR(50) NOT NULL,
    Segundo_Nombre NVARCHAR(50),
    Primer_Apellido NVARCHAR(50) NOT NULL,
    Segundo_Apellido NVARCHAR(50),
    Fecha_Nacimiento DATE,
    Tipo_DNI INT REFERENCES Cls_Catalogo(Id_Catalogo),
    DNI VARCHAR(20) NOT NULL,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Contacto SP LISTO
CREATE TABLE Tbl_Contacto (
    Id_Contacto INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Tipo_Contacto INT REFERENCES Cls_Catalogo(Id_Catalogo),
    Contacto NVARCHAR(100) NOT NULL,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Direcciones SP LISTO
CREATE TABLE Tbl_Direcciones (
    Id_Direccion INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Calle NVARCHAR(100),
    Ciudad NVARCHAR(50),
    Codigo_Postal NVARCHAR(10),
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Departamentos SP LSITO 
CREATE TABLE Tbl_Departamento (
    Id_Departamento INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Descripcion VARCHAR(80),
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Puestos SP LISTO
CREATE TABLE Tbl_Puesto (
    Id_Puesto INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(150),
    Salario DECIMAL(10, 2) NOT NULL,
    Id_Departamento INT REFERENCES Tbl_Departamento(Id_Departamento),
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Gestión de personal SP LISTO 
CREATE TABLE Tbl_Gestion_Personal (
    Id_Gestion INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Fecha_Ingreso DATE NOT NULL,
    Dias_Vacaciones DECIMAL(10,2),
    Permisos NVARCHAR(200),
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Contratos  SP LISTO 
CREATE TABLE Tbl_Contrato (
    Id_Contrato INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Id_Puesto INT REFERENCES Tbl_Puesto(Id_Puesto),
    Tipo_Contrato INT REFERENCES Cls_Catalogo(Id_Catalogo),
    Fecha_Inicio DATE NOT NULL,
    Fecha_Fin DATE,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Proveedores SP LISTO 
CREATE TABLE Tbl_Proveedores (
    Id_Proveedor INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Id_Contacto INT REFERENCES Tbl_Contacto(Id_Contacto),
    Id_Direccion INT REFERENCES Tbl_Direcciones(Id_Direccion),
    RUC NVARCHAR(20) NOT NULL UNIQUE,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Productos  SP LISTO  TRABAJANDO EN LA API ESTE
CREATE TABLE Tbl_Producto (
    Id_Producto INT PRIMARY KEY IDENTITY(1,1),
    Id_Proveedor INT REFERENCES Tbl_Proveedores(Id_Proveedor),
    Detalle NVARCHAR(255) NOT NULL,
    Codigo_Producto NVARCHAR(50),
    Id_Marca INT REFERENCES Cls_Catalogo(Id_Catalogo),
    Id_Tipo_Producto INT REFERENCES Cls_Catalogo(Id_Catalogo),
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Inventario SP LISTO 
CREATE TABLE Tbl_Inventario (
    Id_Inventario INT PRIMARY KEY IDENTITY(1,1),
    Id_Producto INT REFERENCES Tbl_Producto(Id_Producto),
    Cantidad INT NOT NULL,
    Fecha_Vencimiento DATE,
    Fecha_Ingreso DATE,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Entrega agrupada 
CREATE TABLE Tbl_Entrega_Activos (
    Id_Entrega INT PRIMARY KEY IDENTITY(1,1),
    Observaciones NVARCHAR(250),
    Fecha_Entrega DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);


-- Detalle de productos TRABAJAR EN LA API DESDE AQUI
CREATE TABLE Tbl_Entrega_Activos_Item (
    Id_Item INT PRIMARY KEY IDENTITY(1,1),
    Id_Entrega INT REFERENCES Tbl_Entrega_Activos(Id_Entrega),
    Id_Inventario INT REFERENCES Tbl_Inventario(Id_Inventario),
    Cantidad INT NOT NULL
);

-- Activos asignados a una persona, vinculados al grupo de productos entregados
CREATE TABLE Tbl_Activos_Asignados (
    Id_ActivoAsignado INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Id_Entrega INT REFERENCES Tbl_Entrega_Activos(Id_Entrega),
    Tipo_Activo INT REFERENCES Cls_Catalogo(Id_Catalogo),
    Codigo_Interno NVARCHAR(50),
    Fecha_Asignacion DATE DEFAULT GETDATE(),
    Fecha_Devolucion DATE NULL,
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);


-- Roles del sistema api
CREATE TABLE Tbl_Roles (
    Id_Rol INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
	Descripción NVARCHAR(100),
    Fecha_Creación DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);




CREATE TABLE Tbl_Usuarios (
    Id_Usuario INT PRIMARY KEY IDENTITY(1,1),
    Usuario NVARCHAR(50) NOT NULL UNIQUE,
    Contrasena NVARCHAR(255) NOT NULL,
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Id_Rol INT REFERENCES Tbl_Roles(Id_Rol),
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
    Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);




