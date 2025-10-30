# 💻 TechExpert – Sistema de Gestión de Servicio Técnico de PC

## 🧩 Descripción del Proyecto

**TechExpert** es una aplicación web desarrollada en **ASP.NET Core MVC** con **Vue.js**, pensada para la **gestión integral de reparaciones informáticas**.

Permite administrar **clientes, equipos, técnicos, reparaciones y pagos** de manera centralizada.  
El sistema optimiza el trabajo de un servicio técnico, registrando cada reparación con su diagnóstico, técnico asignado y estado, junto con la gestión de pagos y archivos relacionados.

Incluye **seguridad por roles**, manejo de archivos (fotos, comprobantes), y un módulo interactivo desarrollado en **Vue.js** con comunicación AJAX.

---

## ⚙️ Roles del Sistema

### 👑 Administrador
- Control total del sistema.  
- CRUD completo de:
  - Clientes  
  - Equipos  
  - Técnicos  
  - Reparaciones  
  - Pagos  
- Puede modificar usuarios, asignar roles y cambiar su propio avatar.  
- Acceso a reportes generales del sistema.

### 🧑‍🔧 Técnico
- Solo accede a las reparaciones asignadas.  
- Puede modificar el estado del trabajo (“En proceso”, “Finalizado”, etc.).  
- Carga diagnósticos, tareas realizadas y costos.  
- Adjunta imágenes o archivos del proceso de reparación.

### 👤 Cliente
- Visualiza el estado de sus equipos y reparaciones activas.  
- Descarga comprobantes y consulta pagos realizados.  
- Actualiza su información personal y avatar.  

---

## ✨ Funcionalidades Destacadas

### 🧾 Gestión de Clientes, Equipos y Técnicos
- ABM completo con validaciones y paginación.  
- Búsqueda de clientes vía AJAX (para no traer todos los datos).  

### 🔧 Módulo de Reparaciones
- Asociado a un equipo y técnico.  
- Incluye diagnóstico, costo, fechas, estado y tareas realizadas.  
- Relación **1 a 1 con Pago**.  
- Control de acceso por rol.

### 💳 Módulo de Pagos
- Registro único por reparación.  
- Campos: fecha, monto, método y comprobante (archivo).  
- Historial visible por cliente o técnico.

### 🔐 Seguridad y Roles
- Autenticación mediante **ASP.NET Identity** o **JWT Tokens**.  
- Uso de `[Authorize]` y `[Authorize(Roles = "...")]`.  
- Avatares personalizados.

### 🌐 API REST (JWT)
- API protegida con **JWT** para consultas externas.  
- Permite obtener información básica de clientes, equipos y reparaciones en formato JSON.

### ⚡ Integración con Vue.js y AJAX
- Módulo de Reparaciones implementado con **Vue.js**.  
- Carga dinámica de datos sin recargar la página.  

### 🗂️ Manejo de Archivos
- Subida de fotos de equipos y comprobantes de pago.  
- Archivos almacenados de forma segura con rutas dinámicas.

---

## 🛠️ Tecnologías Utilizadas

| Capa | Tecnología |
|------|-------------|
| **Backend** | ASP.NET Core 8 (MVC – C#) |
| **Base de Datos** | MySQL |
| **Acceso a Datos** | ADO.NET / Patrón Repositorio |
| **Frontend** | Vue.js + Razor + Bootstrap 5 |
| **Autenticación** | JWT Tokens y Roles |
| **Arquitectura** | MVC |
| **Control de Versiones** | Git / GitHub |

---

## 🧱 Estructura de Entidades

| Entidad | Descripción | Relación |
|----------|-------------|----------|
| **Usuarios** | Usuarios del cliente y el tecnico | 1 a 1 con Cliente y Usuario |
| **Cliente** | Datos personales del cliente. | 1 a N con Equipo |
| **Equipo** | Información del dispositivo. | 1 a N con Reparación |
| **Técnico** | Personal del servicio técnico. | 1 a N con Reparación |
| **Reparación** | Diagnóstico, costo y estado. | 1 a 1 con Pago |
| **Pago** | Registro del pago por reparación. | FK de Reparación |

