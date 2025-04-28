CREATE TABLE empleados (
    id_empleado INT PRIMARY KEY AUTO_INCREMENT,
    num_empleado VARCHAR(20) UNIQUE NOT NULL,
    nombre_completo VARCHAR(255) NOT NULL,
    curp VARCHAR(18) UNIQUE NOT NULL,
    rfc VARCHAR(13) UNIQUE NOT NULL,
    num_imss VARCHAR(11) UNIQUE NOT NULL,
    nacionalidad VARCHAR(50) NOT NULL,
    es_extranjero BOOLEAN NOT NULL DEFAULT FALSE,
    documento_migratorio VARCHAR(25),
    telefono VARCHAR(15),
    email VARCHAR(100) UNIQUE,
    estatus BOOLEAN NOT NULL DEFAULT True,
   calle_empleado VARCHAR(100) NOT NULL,
   no_int VARCHAR(30) NOT NULL,
   no_ext VARCHAR(30) NOT NULL,
   cp VARCHAR(5) NOT NULL,
   colonia VARCHAR(100) NOT NULL,
   id_estado int,
   CONSTRAINT fk_estado FOREIGN KEY (id_estado) REFERENCES c_estado(id_estado) 
);


CREATE VIEW VEmpleado AS
SELECT 
    e.id_empleado,
    e.num_empleado,
    e.nombre_completo,
    e.curp,
    e.rfc,
    e.num_Imss,
    e.nacionalidad,
    e.es_extranjero,
    e.documento_migratorio,
    e.telefono,
    e.email,
    e.estatus,
    e.calle_empleado,
    e.no_int,
    e.no_ext,
    e.cp,
    e.colonia,
    e.id_estado,
    c.c_estado,
    c.Estado AS estado,
    c.IDPais
FROM empleados e
LEFT JOIN c_estados c ON e.id_estado = c.IDEstado;

INSERT INTO empleados (
    num_empleado, 
    nombre_completo, 
    curp, 
    rfc, 
    num_imss, 
    nacionalidad, 
    es_extranjero, 
    documento_migratorio, 
    telefono, 
    email, 
    estatus, 
    calle_empleado, 
    no_int, 
    no_ext, 
    cp, 
    colonia, 
    id_estado
) VALUES (
    'EMP001', 
    'Juan Pérez Gómez', 
    'PEPJ800101HDFRNS09', 
    'PEPJ800101XYZ', 
    '12345678901', 
    'Mexicana', 
    FALSE, 
    NULL, 
    '5551234567', 
    'juan.perez@example.com', 
    TRUE, 
    'Av. Siempre Viva', 
    '10', 
    'A', 
    '12345', 
    'Colonia Centro', 
    13
);
INSERT INTO empleados (
    num_empleado, 
    nombre_completo, 
    curp, 
    rfc, 
    num_imss, 
    nacionalidad, 
    es_extranjero, 
    documento_migratorio, 
    telefono, 
    email, 
    estatus, 
    calle_empleado, 
    no_int, 
    no_ext, 
    cp, 
    colonia, 
    id_estado
) VALUES (
    'EMP002', 
    'Maria Luna Hernandez', 
    'MALH800101HDFRNAB1', 
    '', 
    '12345678203', 
    'Mexicana', 
    FALSE, 
    NULL, 
    '5551231010', 
    'maria.luna@example.com', 
    TRUE, 
    'Av. juarez', 
    '105', 
    '', 
    '12345', 
    'Colonia Centro', 
    13
);



use certif24_core;

CREATE TABLE incidencias (
    IdIncidencia INT,
    IdEmpleado INT,
    TipoIncidencia VARCHAR(100),
    Gravedad VARCHAR(20),
    Descripcion TEXT,
    FechaIncidencia DATETIME,
    Responsable VARCHAR(100),
    AccionTomada TEXT,
    Estado VARCHAR(50),
    FechaResolucion DATETIME NULL,
    Observaciones TEXT,
    FirmaSupervisor VARCHAR(200) NULL,
    DocumentoAdjunto VARCHAR(255) NULL,
    ImpactoDesempeno TEXT,
    NotasComite TEXT
);







select*from documentos_empleado 






