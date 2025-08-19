	Create Table TipoCorrespondencia(
	IDTipoDocto IDENTITY(1,1) NOT NULL primary key,
	Descripcion [nvarchar](100) NOT NULL,
	Procedencia nchar(1)
	);
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Amparo', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Causa Penal', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Comunicado Oficial', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Correspondencia de otras instituciones', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Invitaciòn', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Normativa', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Notificaciòn', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitudes', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Otros', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Entrega Recepción', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Circular', 'E');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Exhorto', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Invitación', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Manuales', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Oficios', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Permisos', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('POA', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Politicas Internas', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Procedimientos', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Requerimientos', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitudes', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de Autorización', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de Viaticos', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de Permisos o Vacaciones', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Tarjeta Informativa', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Otros', 'I');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitudes generales', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitudes de apoyo económico', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de apoyo en pago de Agua', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de apoyo en pago Predial', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de condonaciones multas', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de condonaciones en emision documentos', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de descuento', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de descuento en traslados', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de descuento en licencias de construcciòn', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitudes por multas mal aplicadas', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Solicitud de Fondo Fijo', 'A');
	INSERT INTO TipoCorrespondencia(Descripcion, Procedencia) values ('Otros', 'A');
	
	Create Table EstadoCorrespondencia(
	IDEstado int IDENTITY(1,1) NOT NULL primary key,
	Estado [nvarchar](100) NOT NULL
	);
	INSERT INTO EstadoCorrespondencia(Estado) values ('Recepcionado');
	INSERT INTO EstadoCorrespondencia(Estado) values ('Turnado');
	INSERT INTO EstadoCorrespondencia(Estado) values ('En Proceso');
	INSERT INTO EstadoCorrespondencia(Estado) values ('Autorizado');
	INSERT INTO EstadoCorrespondencia(Estado) values ('Atendido');
	
	Create Table TipoBeneficio(
	IDBeneficio int IDENTITY(1,1) NOT NULL primary key,
	Beneficio [nvarchar](100) NOT NULL
	);
	INSERT INTO TipoBeneficio(Beneficio) values ('Condonación');
	INSERT INTO TipoBeneficio(Beneficio) values ('Descuento');
	INSERT INTO TipoBeneficio(Beneficio) values ('NA');

	CREATE TABLE Correspondencia (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Clasificacion NVARCHAR(20) NOT NULL, -- 'Externa', 'Interna', 'Apoyo'
    NoOficio NVARCHAR(MAX) NOT NULL,
    IDTipoDocto INT NULL FOREIGN KEY REFERENCES TipoCorrespondencia, -- solo aplica en externa
    FechaHora DATETIME NULL,
    EntidadEmisora NVARCHAR(100) NULL  DEFAULT(''), -- solo externa
    Asunto NVARCHAR(MAX) NULL,
    Telefono NVARCHAR(100) NULL,
    SellosCorrespondientes NVARCHAR(MAX) NULL,
    UsuarioFirma NVARCHAR(MAX) NULL,
    Observaciones NVARCHAR(MAX) NULL,
    IDEstado INT NOT NULL FOREIGN KEY REFERENCES EstadoCorrespondencia,
    Area NVARCHAR(MAX) NULL,
    DepartamentoDirigido NVARCHAR(MAX) NULL,  --IDDEpartamento Foreign key references departamentos
    RecibioApoyo BIT NULL DEFAULT(0),
    IDBeneficio INT NULL FOREIGN KEY REFERENCES TipoBeneficio, -- solo para apoyo
    PorcentajeBeneficio INT NULL DEFAULT(0),
    ApoyoEconomicoMonto DECIMAL(15,2) NULL DEFAULT(0),
    Facebook NVARCHAR(50) NULL DEFAULT(''),
    Twitter NVARCHAR(50) NULL DEFAULT(''),
    OtraRedSocial NVARCHAR(50) NULL DEFAULT(''),
    Status NVARCHAR(10) NULL DEFAULT('Activo'),
    Ruta NVARCHAR(100),
    Documento NVARCHAR(100)
);
	CREATE TABLE SeguimientoCorrespondencia (
	IDSeguimiento INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	IDCorrespondencia INT NOT NULL,
	TipoCorrespondencia NVARCHAR(20) NOT NULL, -- 'Externa', 'Interna', 'Apoyo'
	FechaSeguimiento DATETIME NOT NULL DEFAULT GETDATE(),
	AreaResponsable NVARCHAR(100) NOT NULL,
	UsuarioResponsable NVARCHAR(100) NOT NULL,
	Observaciones NVARCHAR(MAX) NULL,
	AccionesTomadas NVARCHAR(MAX) NULL,
	[IDEstado] int not NULL foreign key references EstadoCorrespondencia,
	DocumentoAdjunto NVARCHAR(100) NULL,
	RutaAdjunto NVARCHAR(100) NULL
);
CREATE TABLE HistorialTurnoCorrespondencia (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    IDCorrespondencia INT NOT NULL,
    Clasificacion NVARCHAR(20) NOT NULL, -- 'Externa', 'Interna', 'Apoyo'
    TurnadoPor NVARCHAR(100) NOT NULL, -- Quien vuelve a turnar  --IDDEpartamento Foreign key references departamentos
    TurnadoA NVARCHAR(100) NOT NULL, -- A quién se turna ahora  
    DepartamentoDestino NVARCHAR(100) NOT NULL, --IDDEpartamento Foreign key references departamentos  (IDDepartamentos) revisar como se llama y agregar uno que diga todos los departementos
	Area NVARCHAR(MAX) NULL,
    FechaHoraTurno DATETIME NOT NULL DEFAULT GETDATE(),
);

CREATE VIEW CorrespondenciaExterna AS
SELECT * FROM Correspondencia WHERE Clasificacion = 'Externa';

CREATE VIEW CorrespondenciaInterna AS
SELECT * FROM Correspondencia WHERE Clasificacion = 'Interna';

CREATE VIEW CorrespondenciaApoyo AS
SELECT * FROM Correspondencia WHERE Clasificacion = 'Apoyo';