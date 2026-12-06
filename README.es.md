# MiniTienda

[English](./README.md) | **Español**

Sistema de escritorio para punto de venta, control de inventario y facturación desarrollado en C# con Windows Forms sobre .NET 8. Está adaptado al esquema comercial venezolano, con manejo simultáneo de precios en dólares y bolívares, cálculo de IVA, exenciones, retenciones fiscales e IGTF, y emisión de facturas en PDF.

## Capturas de pantalla

![Panel principal y tasa de cambio](./assets/screenshots/dashboard.png)

| Inicio de sesión | Gestión de inventario |
| :---: | :---: |
| ![Ventana de inicio de sesión](./assets/screenshots/login.png) | ![Tabla de inventario](./assets/screenshots/inventory.png) |
| **Carrito de venta (conversión a Bs. y retención)** | **Facturación fiscal en PDF (USD + IVA + IGTF)** |
| ![Carrito de venta](./assets/screenshots/pos-cart.png) | ![Ventana de facturación](./assets/screenshots/invoicing.png) |

## Contexto del proyecto

La primera versión de este sistema se desarrolló durante el semestre B-2024 como proyecto de la asignatura Programación 2 de Ingeniería de Sistemas en la Universidad de los Andes (ULA). En 2026 retomé el código base con asistencia de herramientas de inteligencia artificial para depurar errores de cálculo y sesión, reforzar las validaciones de datos y estabilizar el flujo completo de inventario, usuarios y facturación.

## Funcionalidades principales

- Gestión de inventario con carga manual e importación por lotes mediante archivos CSV, control de existencias y reactivación de artículos.
- Módulo de ventas con carrito dinámico, conversión entre dólares (USD) y bolívares (VES) según tasa de cambio configurable, productos exentos de IVA, cálculo de IGTF (3%) y retención de IVA (75%) para contribuyentes especiales.
- Generación y consulta de facturas en formato PDF asociadas a los datos fiscales (Cédula/RIF y dirección) de cada cliente.
- Control de acceso por roles (administrador y empleado), almacenamiento cifrado de usuarios (`AES` + hashes `BCrypt`) y confirmación de credenciales de administrador para operaciones restringidas.
- Panel principal con resumen de operaciones y gráficas estadísticas.

## Tecnologías

- C# y .NET 8 (`net8.0-windows`, Windows Forms)
- Guna.UI2.WinForms y Guna.Charts.WinForms para componentes visuales y gráficas
- BCrypt.Net-Next y `System.Security.Cryptography` para autenticación y resguardo de credenciales
- Newtonsoft.Json y persistencia local en archivos estructurados (`CSV` / `DAT`)

## Instalación y ejecución

### Requisitos previos

- Sistema operativo Windows 10 o Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Opcional: Visual Studio 2022 o superior con la carga de trabajo de desarrollo de escritorio de .NET

### Pasos de instalación

1. Clona el repositorio:
   ```bash
   git clone https://github.com/Kiwiezzz/MiniTienda.git
   cd MiniTienda
   ```

2. Restaura las dependencias y compila el proyecto:
   ```bash
   dotnet restore
   dotnet build -c Release
   ```

3. Inicia la aplicación:
   ```bash
   dotnet run
   ```
   Si prefieres usar Visual Studio, abre `MiniTienda.sln` y presiona `F5`.

### Configuración del primer usuario administrador

Al ejecutar la aplicación por primera vez en limpio, la base local de usuarios estará vacía. Para registrar la primera cuenta de administrador:

1. En la ventana de inicio de sesión, mantén presionada la tecla `Ctrl` y escribe en orden `R`, `O`, `O`, `T`.
2. Ingresa el usuario `root` y la contraseña `root`, y pulsa entrar.
3. Se abrirá el formulario de administración inicial desde donde podrás crear tu usuario administrador definitivo e iniciar sesión normalmente.

## Créditos

La entrega académica original del semestre B-2024 en la Universidad de los Andes se desarrolló en equipo junto a compañeros de la asignatura Programación 2 ([repositorio grupal original](https://github.com/Ula-projects/MiniTienda)). Este repositorio recoge la depuración y estabilización independiente realizada en 2026 para portafolio.
