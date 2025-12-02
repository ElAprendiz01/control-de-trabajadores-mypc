CREATE DATABASE Registro_De_Empleado_MyPC;
GO


USE Registro_De_Empleado_MyPC;
GO
-- Estado
CREATE TABLE Cls_Estado (
    Id_Estado INT PRIMARY KEY IDENTITY(1,1),
    Estado NVARCHAR(30) NOT NULL,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
	Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Activo BIT NOT NULL
);

-- Tipo_Catalogo
CREATE TABLE Cls_Tipo_Catalogo (
    Id_Tipo_Catalogo INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Fecha_Creacion DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
	Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Activo BIT NOT NULL
);



-- Catalogo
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


-- Datos_Personales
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


-- Contacto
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

-- Direcciones
CREATE TABLE Tbl_Direcciones (
    Id_Direccion INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
	--agregar referecnia a tabla de proveedores
    Calle NVARCHAR(100),
    Ciudad NVARCHAR(50),
    Codigo_Postal NVARCHAR(10),
    Fecha_Creacion DATE DEFAULT GETDATE(),
	Fecha_Modificacion DATETIME NOT NULL,
	Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Departamento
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

-- Puesto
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

-- Gestion_Personal 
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

-- Contrato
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

-- Activos_Asignados
CREATE TABLE Tbl_Activos_Asignados (
    Id_ActivoAsignado INT PRIMARY KEY IDENTITY(1,1),
    Id_Persona INT REFERENCES Tbl_Datos_Personales(Id_Persona),
    Tipo_Activo INT REFERENCES Cls_Catalogo(Id_Catalogo),
	-- referenciar 
    Codigo_Interno NVARCHAR(50),
    Fecha_Asignacion DATE DEFAULT GETDATE(),
    Fecha_Devolucion DATE NULL,
	Fecha_Modificacion DATETIME NOT NULL,
	Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Roles
CREATE TABLE Tbl_Roles (
    Id_Rol INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
	Fecha_creación DATE DEFAULT GETDATE(),
    Fecha_Modificacion DATETIME NOT NULL,
	Id_Creador INT NOT NULL,
    Id_Modificador INT NOT NULL,
    Id_Estado INT REFERENCES Cls_Estado(Id_Estado)
);

-- Usuarios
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

