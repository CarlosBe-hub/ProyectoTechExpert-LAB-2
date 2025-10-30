# 💻 TechExpert – Sistema de Gestión de Servicio Técnico

## 🧩 Descripción del Proyecto

**TechExpert** es una aplicación web desarrollada en **ASP.NET Core MVC** con **Vue.js**, diseñada para la **gestión integral de reparaciones informáticas** dentro del taller, incluyendo el control de **inventario** y el uso de insumos.

El sistema permite a los usuarios internos administrar **clientes, equipos, técnicos, reparaciones, pagos** y **stock** de manera centralizada. El enfoque está en el flujo de trabajo del personal del taller.

Incluye **seguridad por roles**, manejo de archivos (fotos, comprobantes), y un módulo interactivo desarrollado en **Vue.js** con comunicación AJAX.

---

## ⚙️ Roles del Sistema

### 👑 Administrador
- Control total del sistema.
- CRUD completo de: **Clientes**, Equipos, Técnicos, Reparaciones, Pagos y Stock.
- Puede modificar usuarios, asignar roles y cambiar su propio avatar.
- Acceso a reportes generales del sistema y de consumo de stock.

### 🧑‍🔧 Técnico
- **Crea el registro del Cliente** y asocia el **Equipo** al cliente correspondiente.
- Solo accede a las reparaciones asignadas.
- Puede modificar el estado del trabajo, cargar diagnósticos, tareas realizadas y costos.
- Registra el consumo de insumos/partes mediante la tabla **ReparacionInsumo**.
- Adjunta imágenes o archivos del proceso de reparación.

---

## ✨ Funcionalidades Destacadas

### 🧾 Gestión de Clientes, Equipos y Técnicos
- **La creación de Clientes y la asociación de Equipos es realizada por el rol Técnico.**
- ABM completo de Clientes, Equipos y Técnicos con validaciones y paginación.
- Búsqueda de Clientes vía AJAX (para no traer todos los datos) al registrar un Equipo.

### ⚙️ Control de Stock e Insumos
- **Stock:** ABM para gestionar inventario de piezas y repuestos.
- **ReparacionInsumo (Tabla Asociativa):** Permite registrar qué insumos y cuánta cantidad fueron utilizados en cada reparación.

### 🔧 Módulo de Reparaciones
- Asociado a un equipo y técnico.
- Incluye diagnóstico, costo, fechas, estado y tareas realizadas.
- Relación **N:M** con **Stock** (a través de `ReparacionInsumo`).

### 💳 Módulo de Pagos
- Registro único por reparación.
- Historial visible por técnico.

### 🔐 Seguridad y Roles
- Autenticación mediante **ASP.NET Identity** o **JWT Tokens**.
- Uso de `[Authorize]` y `[Authorize(Roles = "...")]` para restringir el acceso del personal.

### 🌐 API REST (JWT)
- API protegida con **JWT** para consultas externas.
- Permite obtener información básica de equipos y reparaciones en formato JSON.

### ⚡ Integración con Vue.js y AJAX
- Módulo de **Reparaciones** o **Stock** implementado con **Vue.js**.

### 🗂️ Manejo de Archivos
- Subida de fotos de equipos y comprobantes de pago.

---

## 🛠️ Tecnologías Utilizadas

| Capa | Tecnología |
| :--- | :--- |
| **Backend** | ASP.NET Core 8 (MVC – C#) |
| **Base de Datos** | MySQL |
| **Acceso a Datos** | ADO.NET / Patrón Repositorio |
| **Frontend** | Vue.js + Razor + Bootstrap 5 |
| **Autenticación** | JWT Tokens y Roles |
| **Arquitectura** | MVC |
| **Control de Versiones** | Git / GitHub |

---

## 🧱 Estructura de Entidades (Modelo Relacional)

| Entidad | Descripción | Relación Clave |
| :--- | :--- | :--- |
| **Usuario** (PENDIENTE) | Autenticación y credenciales de acceso. | 1 a 1 con Técnico |
| **Cliente** | **Datos personales del cliente (Almacenado, no tiene acceso al sistema).** | **1 a N con Equipo** |
| **Equipo** | Información del dispositivo. | **1 a N con Reparación** |
| **Técnico** | Personal del servicio técnico. | **1 a N con Reparación** |
| **Reparación** | Diagnóstico, costo, estado. | **1 a 1 con Pago** |
| **Stock** | Piezas y repuestos en inventario. | **N a M con Reparación** (vía `ReparacionInsumo`) |
| **ReparacionInsumo** | Detalle de insumos usados por reparación. | Tabla Asociativa (N:M) |
| **Pago** | Registro del pago por reparación. | FK de Reparación |