CREATE DATABASE IF NOT EXISTS techexpert
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE techexpert;

CREATE TABLE Tecnico (
    IdTecnico INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(80) NOT NULL,
    Apellido VARCHAR(80) NOT NULL,
    Especialidad VARCHAR(100) NOT NULL,
    Telefono VARCHAR(30) NULL,
    Email VARCHAR(120) NOT NULL UNIQUE,
    Activo TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB;

CREATE TABLE Usuario (
    IdUsuario INT AUTO_INCREMENT PRIMARY KEY,
    NombreUsuario VARCHAR(60) NOT NULL UNIQUE,
    Email VARCHAR(120) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Rol VARCHAR(20) NOT NULL CHECK (Rol IN ('Administrador', 'Tecnico')),
    Avatar VARCHAR(255) NULL,
    IdTecnico INT NULL UNIQUE,
    Activo TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT fk_usuario_tecnico
        FOREIGN KEY (IdTecnico) REFERENCES Tecnico(IdTecnico)
        ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE Cliente (
    IdCliente INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(80) NOT NULL,
    Apellido VARCHAR(80) NOT NULL,
    Telefono VARCHAR(30) NOT NULL,
    Email VARCHAR(120) NULL,
    DNI VARCHAR(20) NOT NULL UNIQUE,
    Direccion VARCHAR(180) NULL,
    Activo TINYINT(1) NOT NULL DEFAULT 1,
    INDEX idx_cliente_nombre (Apellido, Nombre)
) ENGINE=InnoDB;

CREATE TABLE Equipo (
    IdEquipo INT AUTO_INCREMENT PRIMARY KEY,
    Tipo VARCHAR(50) NOT NULL,
    Marca VARCHAR(60) NOT NULL,
    Modelo VARCHAR(80) NOT NULL,
    NroSerie VARCHAR(100) NULL,
    Foto VARCHAR(255) NULL,
    IdCliente INT NOT NULL,
    Activo TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT fk_equipo_cliente
        FOREIGN KEY (IdCliente) REFERENCES Cliente(IdCliente),
    INDEX idx_equipo_cliente (IdCliente),
    INDEX idx_equipo_serie (NroSerie)
) ENGINE=InnoDB;

CREATE TABLE Stock (
    IdStock INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(120) NOT NULL,
    Categoria VARCHAR(60) NOT NULL,
    Cantidad INT NOT NULL DEFAULT 0 CHECK (Cantidad >= 0),
    PrecioUnitario DECIMAL(12,2) NOT NULL CHECK (PrecioUnitario >= 0),
    Descripcion TEXT NULL,
    Imagen VARCHAR(255) NULL,
    Estado VARCHAR(30) NOT NULL DEFAULT 'Disponible',
    FechaIngreso DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Activo TINYINT(1) NOT NULL DEFAULT 1,
    INDEX idx_stock_nombre (Nombre),
    INDEX idx_stock_categoria (Categoria)
) ENGINE=InnoDB;

CREATE TABLE Reparacion (
    IdReparacion INT AUTO_INCREMENT PRIMARY KEY,
    FechaIngreso DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FechaEgreso DATETIME NULL,
    MotivoIngreso TEXT NOT NULL,
    Diagnostico TEXT NULL,
    TrabajoRealizado TEXT NULL,
    Costo DECIMAL(12,2) NOT NULL DEFAULT 0.00 CHECK (Costo >= 0),
    Estado VARCHAR(30) NOT NULL DEFAULT 'Ingresado',
    IdEquipo INT NOT NULL,
    IdTecnico INT NOT NULL,
    CONSTRAINT fk_reparacion_equipo
        FOREIGN KEY (IdEquipo) REFERENCES Equipo(IdEquipo),
    CONSTRAINT fk_reparacion_tecnico
        FOREIGN KEY (IdTecnico) REFERENCES Tecnico(IdTecnico),
    INDEX idx_reparacion_estado (Estado),
    INDEX idx_reparacion_tecnico (IdTecnico),
    INDEX idx_reparacion_fecha (FechaIngreso)
) ENGINE=InnoDB;

CREATE TABLE ReparacionInsumo (
    IdReparacionInsumo INT AUTO_INCREMENT PRIMARY KEY,
    IdReparacion INT NOT NULL,
    IdStock INT NOT NULL,
    CantidadUsada INT NOT NULL CHECK (CantidadUsada > 0),
    Subtotal DECIMAL(12,2) NOT NULL CHECK (Subtotal >= 0),
    UNIQUE KEY uq_reparacion_stock (IdReparacion, IdStock),
    CONSTRAINT fk_repinsumo_reparacion
        FOREIGN KEY (IdReparacion) REFERENCES Reparacion(IdReparacion)
        ON DELETE CASCADE,
    CONSTRAINT fk_repinsumo_stock
        FOREIGN KEY (IdStock) REFERENCES Stock(IdStock)
) ENGINE=InnoDB;

CREATE TABLE Pago (
    IdPago INT AUTO_INCREMENT PRIMARY KEY,
    FechaPago DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Monto DECIMAL(12,2) NOT NULL CHECK (Monto >= 0),
    MetodoPago VARCHAR(30) NOT NULL,
    Comprobante VARCHAR(255) NULL,
    Observaciones TEXT NULL,
    IdReparacion INT NOT NULL UNIQUE,
    CONSTRAINT fk_pago_reparacion
        FOREIGN KEY (IdReparacion) REFERENCES Reparacion(IdReparacion)
) ENGINE=InnoDB;

-- ============================================================
-- Datos iniciales de prueba
-- IMPORTANTE: reemplazá 'REEMPLAZAR_HASH_...' por hashes reales
-- generados con BCrypt.Net.BCrypt.HashPassword("...") en tu app
-- ============================================================

INSERT INTO Tecnico (Nombre, Apellido, Especialidad, Telefono, Email) VALUES
('Martín', 'Gómez', 'Hardware y Desktop', '2664001122', 'martin@techexpert.com'),
('Lucía', 'Fernández', 'Notebooks y Software', '2664003344', 'lucia@techexpert.com');

INSERT INTO Usuario (NombreUsuario, Email, PasswordHash, Rol, Avatar, IdTecnico) VALUES
('admin', 'admin@techexpert.com', 'REEMPLAZAR_HASH_ADMIN', 'Administrador', NULL, NULL),
('mgomez', 'tecnico@techexpert.com', 'REEMPLAZAR_HASH_TECNICO', 'Tecnico', NULL, 1);

INSERT INTO Cliente (Nombre, Apellido, Telefono, Email, DNI, Direccion) VALUES
('Sofía', 'Peralta', '2664112233', 'sofia@ejemplo.com', '38123456', 'Av. Illia 450'),
('Lucas', 'Morales', '2664445566', 'lucas@ejemplo.com', '40987654', 'Belgrano 120'),
('Ana', 'Ríos', '2664778899', NULL, '35456789', 'San Martín 890');

INSERT INTO Equipo (Tipo, Marca, Modelo, NroSerie, Foto, IdCliente) VALUES
('Desktop', 'Personalizada', 'ATX i5', 'SN-DESK-001', NULL, 1),
('Notebook', 'Lenovo', 'IdeaPad 3', 'SN-LEN-204', NULL, 2),
('Notebook', 'HP', 'Pavilion 15', 'SN-HP-883', NULL, 3);

-- 6 ítems para probar paginado de a 5 en Vue.js desde el primer momento
INSERT INTO Stock (Nombre, Categoria, Cantidad, PrecioUnitario, Descripcion, Estado) VALUES
('Pasta térmica Arctic MX-4 4g', 'Insumos', 15, 12000.00, 'Jeringa 4g para CPU/GPU', 'Disponible'),
('SSD Kingston 480GB SATA', 'Almacenamiento', 6, 55000.00, 'Unidad 2.5 pulgadas', 'Disponible'),
('RAM DDR4 8GB 3200MHz', 'Memorias', 8, 32000.00, 'DIMM escritorio', 'Disponible'),
('RAM DDR4 8GB SODIMM', 'Memorias', 5, 34000.00, 'Módulo para notebook', 'Disponible'),
('Fuente 600W 80 Plus', 'Fuentes', 3, 75000.00, 'ATX certificada', 'Disponible'),
('Alcohol isopropílico 500ml', 'Limpieza', 10, 8500.00, 'Pureza 99%', 'Disponible');

INSERT INTO Reparacion (FechaIngreso, FechaEgreso, MotivoIngreso, Diagnostico, TrabajoRealizado, Costo, Estado, IdEquipo, IdTecnico) VALUES
('2026-12-10 10:00:00', '2026-12-12 17:30:00', 'Muy lenta y calienta mucho', 'SSD con sectores defectuosos y pasta reseca', 'Reemplazo de SSD y mantenimiento térmico', 87000.00, 'Finalizada', 1, 1),
('2026-12-18 09:30:00', NULL, 'No da imagen al encender', NULL, NULL, 0.00, 'Ingresado', 2, 1);

INSERT INTO ReparacionInsumo (IdReparacion, IdStock, CantidadUsada, Subtotal) VALUES
(1, 1, 1, 12000.00),
(1, 2, 1, 55000.00);

INSERT INTO Pago (FechaPago, Monto, MetodoPago, Comprobante, Observaciones, IdReparacion) VALUES
('2026-12-12 18:00:00', 87000.00, 'Transferencia', NULL, 'Pago total al retirar el equipo', 1);