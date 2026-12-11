<div align="center">

![KallpaGymOS — El centro de control de tu gimnasio. Socios, accesos y caja en un mismo lugar.](docs/assets/readme-cover.svg)

# KallpaGymOS

**Menos fricción en recepción. Más claridad para gestionar tu gimnasio.**

Una aplicación web para conectar socios, membresías, asistencia y caja en la operación diaria.

<p>
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square" />
  <img alt="ASP.NET Core MVC" src="https://img.shields.io/badge/ASP.NET_Core-MVC-232833?style=flat-square" />
  <img alt="Base de datos SQL Server" src="https://img.shields.io/badge/SQL_Server-EF_Core_10-232833?style=flat-square" />
  <a href="LICENSE"><img alt="Licencia MIT" src="https://img.shields.io/badge/Licencia-MIT-A3E635?style=flat-square&amp;labelColor=232833" /></a>
</p>

<p>
  <a href="#producto">Producto</a> ·
  <a href="#experiencia">Experiencia</a> ·
  <a href="#instalacion">Instalación</a> ·
  <a href="#arquitectura">Arquitectura</a> ·
  <a href="#alcance">Alcance actual</a>
</p>

</div>

---

<a id="producto"></a>

## Una operación conectada

KallpaGymOS reúne las tareas de recepción y administración en una interfaz en español: registrar un socio, asignarle un plan, cobrar su membresía, validar su ingreso y consultar los movimientos del gimnasio.

El contexto local está presente en la operación: identificación por DNI, importes en soles y registro de pagos por efectivo, Yape, Plin, tarjeta o transferencia.

| Área | Qué puedes hacer |
| :--- | :--- |
| **Dashboard** | Consultar socios activos, membresías vigentes, personas dentro del gimnasio, ingresos y próximos vencimientos. |
| **Socios** | Gestionar fichas, fotografías, estado del socio, historial y carnet QR imprimible. |
| **Recepción** | Validar accesos por DNI o QR, registrar salidas y revisar las asistencias del día. |
| **Membresías** | Registrar un plan junto con su pago, emitir un comprobante y gestionar cambios de estado, incluido el congelamiento. |
| **Caja y reportes** | Filtrar movimientos por fechas y exportar pagos y asistencias a CSV. |
| **Personal y auditoría** | Administrar cuentas, trabajar con roles y consultar el registro de acciones del sistema. |
| **Identidad del gimnasio** | Configurar nombre, logo, datos de contacto, pie de recibo y plantilla de recordatorio por WhatsApp. |
| **Periféricos** | Probar lector QR USB, cámara, audio e impresión desde el navegador en papel de 58 u 80 mm. |

### Del registro al siguiente entrenamiento

1. **Prepara tu gimnasio.** Configura la marca, crea planes y habilita las cuentas del personal.
2. **Registra al socio.** Completa su ficha y genera su carnet QR.
3. **Activa su membresía.** Selecciona el plan, registra el pago y entrega el comprobante.
4. **Valida cada visita.** Introduce el DNI o escanea el QR para conocer el estado de acceso y registrar la asistencia.
5. **Supervisa la operación.** Consulta caja, vencimientos y actividad desde el panel.

<a id="experiencia"></a>

## Diseñado alrededor de la recepción

La interfaz usa una base oscura con acento lima, navegación lateral y tarjetas que organizan la información por tarea. El acceso a **Check-in** y la búsqueda de socios se mantienen en la cabecera de la aplicación.

| Decisión de interfaz | Aplicación en el producto |
| :--- | :--- |
| **Estado y acción juntos** | El resultado de acceso muestra identidad, situación de la membresía y un mensaje que explica la decisión. |
| **Señales complementarias** | Las validaciones combinan texto, color y alertas sonoras; los vencimientos próximos reciben un aviso específico. |
| **Jerarquía para datos operativos** | Plus Jakarta Sans para la interfaz y JetBrains Mono para cifras y elementos de lectura rápida. |
| **Personalización visual** | Cinco acentos disponibles: lima, cian, naranja, violeta y fucsia; la elección se conserva en el navegador. |
| **Continuidad entre pantalla y papel** | Vistas de impresión para carnets, comprobantes y pruebas de ticketera. |

La búsqueda acepta DNI, nombre o QR. En recepción, un socio con un ingreso abierto del día se identifica como **ya dentro**, permitiendo registrar su salida. Las membresías próximas a vencer muestran un aviso cuando quedan cinco días o menos.

<a id="instalacion"></a>

## Ejecutar en local

La siguiente guía usa **PowerShell en Windows** y una instancia de SQL Server con autenticación de Windows. Ejecuta los comandos desde la raíz del repositorio y conserva la misma sesión de terminal.

### 1. Prepara el entorno

Necesitas Git, el SDK de **.NET 10**, SQL Server en ejecución y acceso a NuGet para restaurar las dependencias. La cuenta que conecta a SQL Server debe poder crear la base de datos y aplicar las migraciones.

```powershell
git clone https://github.com/Lobbyfun/Fitness.git
cd Fitness
dotnet restore KallpaGymOS.slnx
```

Instala la herramienta de Entity Framework Core si todavía no la tienes:

```powershell
dotnet tool install --global dotnet-ef --version "10.0.*"
```

Si ya está instalada, comprueba la versión con `dotnet ef --version`. Para actualizarla a la familia usada por el proyecto, ejecuta `dotnet tool update --global dotnet-ef --version "10.0.*"`.

### 2. Configura la conexión y el primer administrador

La configuración incluida apunta a `localhost` y a la base `KallpaGymOS_DB`. Puedes reemplazarla para esta sesión sin editar archivos versionados:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Database=KallpaGymOS_DB;Trusted_Connection=True;TrustServerCertificate=True;'
$env:Seed__AdminEmail = Read-Host 'Correo del administrador'
$claveInicial = Read-Host 'Contraseña inicial del administrador' -AsSecureString
$env:Seed__AdminPassword = [System.Net.NetworkCredential]::new('', $claveInicial).Password
Remove-Variable claveInicial
```

Usa una contraseña propia con mayúsculas, minúsculas y números. Para una instancia Express, sustituye `Server=localhost` por el nombre real de tu instancia, por ejemplo `Server=.\SQLEXPRESS`.

> [!IMPORTANT]
> Configura el administrador **antes del primer arranque**. El seeder contiene credenciales de demostración como alternativa si no recibe configuración. Las variables `Seed__AdminEmail` y `Seed__AdminPassword` crean la cuenta inicial cuando todavía no existe un administrador; no cambian la contraseña de una cuenta ya creada. Para eso, utiliza las opciones de cuenta o administración de personal.

### 3. Crea la base de datos

Aplica las migraciones que ya están incluidas en el proyecto:

```powershell
dotnet ef database update --project src/KallpaGymOS.Infrastructure --startup-project src/KallpaGymOS.Web
```

La aplicación espera que el esquema exista al iniciar; no ejecuta las migraciones automáticamente.

### 4. Inicia la aplicación

```powershell
dotnet build KallpaGymOS.slnx
dotnet dev-certs https --trust
dotnet run --project src/KallpaGymOS.Web --launch-profile https
```

Abre **https://localhost:7186** e inicia sesión con el correo y la contraseña del paso 2. El perfil HTTP también está disponible en `http://localhost:5182` con `--launch-profile http`.

**Primer recorrido recomendado:** Configuración → Planes → Personal → Socios → Membresías → Asistencias.

<details>
<summary><strong>Configuración disponible</strong></summary>

Las variables de entorno usan `__` para representar los niveles de configuración de ASP.NET Core.

| Variable | Uso |
| :--- | :--- |
| `ConnectionStrings__DefaultConnection` | Conexión a SQL Server. |
| `Seed__AdminEmail` | Correo del administrador inicial. |
| `Seed__AdminPassword` | Contraseña del administrador inicial. |
| `Seed__RecepEmail` | Correo opcional para crear el primer recepcionista. |
| `Seed__RecepPassword` | Contraseña propia para esa cuenta de recepción. |

El recepcionista inicial se crea cuando se proporciona su correo y todavía no existe una cuenta con ese rol. Define también su contraseña para evitar la alternativa de demostración del seeder.

Las variables definidas con `$env:` duran durante esta sesión de PowerShell. Un archivo `.env` o `appsettings.Local.json` no se carga automáticamente en la configuración actual.

</details>

<details>
<summary><strong>Si algo no inicia</strong></summary>

| Síntoma | Qué revisar |
| :--- | :--- |
| El SDK no reconoce `net10.0` o la solución | Confirma que `dotnet --list-sdks` incluya el SDK 10. |
| No se encuentra `dotnet ef` | Instala la herramienta y verifica que su directorio global esté en `PATH`; después, abre otra terminal y vuelve a definir las variables del paso 2. |
| Error de conexión o inicio de sesión en SQL Server | Revisa el servicio, el nombre de instancia y los permisos de la cuenta de Windows. |
| Faltan tablas de Identity | Aplica las migraciones antes de arrancar la web. |
| El navegador no habilita la cámara | Usa HTTPS o localhost, concede permisos y comprueba que otra aplicación no esté usando el dispositivo. |
| Faltan gráficos, iconos o lectura QR por cámara | Revisa la conexión a internet: algunas dependencias del frontend se cargan desde CDN. |

</details>

<a id="arquitectura"></a>

## Una base organizada por responsabilidades

La solución contiene cuatro proyectos. Las flechas muestran las referencias entre ellos:

```mermaid
flowchart LR
    Web["Web · ASP.NET Core MVC"] --> Application["Application · Interfaces y DTOs"]
    Web --> Infrastructure["Infrastructure · Servicios y persistencia"]
    Infrastructure --> Application
    Infrastructure --> Domain["Domain · Entidades y enums"]
    Application --> Domain
    Infrastructure --> SQL[(SQL Server)]
```

```text
KallpaGymOS.slnx
src/
├── KallpaGymOS.Domain/          Entidades y estados del negocio
├── KallpaGymOS.Application/     Contratos de servicios y DTOs
├── KallpaGymOS.Infrastructure/  Servicios, DbContext, Identity y migraciones
└── KallpaGymOS.Web/             Controllers, vistas Razor y recursos web
```

| Capa | Tecnologías |
| :--- | :--- |
| **Aplicación web** | C# · .NET 10 · ASP.NET Core MVC · Razor |
| **Persistencia** | Entity Framework Core 10 · SQL Server |
| **Autenticación** | ASP.NET Core Identity · cookies · roles `Admin` y `Recepcionista` |
| **Interfaz** | Bootstrap · Bootstrap Icons · CSS personalizado · JavaScript |
| **Visualización e interacción** | Chart.js · GSAP · QRCode.js · html5-qrcode |

Las fotografías y los logos se guardan en `src/KallpaGymOS.Web/wwwroot/uploads/`, una ruta excluida de Git. El servicio admite JPG, JPEG, PNG y WebP de hasta 2 MB por archivo.

<a id="alcance"></a>

## Alcance actual

El repositorio implementa la operación por **DNI y QR**. Estas precisiones ayudan a evaluar las integraciones disponibles:

| Función | Implementación actual |
| :--- | :--- |
| **Biometría** | No hay integración con lectores de huella o reconocimiento facial. |
| **WhatsApp** | Enlaces con mensaje prellenado para envío manual; no hay un bot de recordatorios automáticos. |
| **Pagos** | Registro del método, monto y referencia; no hay procesamiento ni verificación automática con una pasarela. |
| **Suscripción Básico / Pro** | Configuración de plan y vigencia desde la aplicación; no incluye cobro recurrente integrado. |
| **Impresión** | Usa el diálogo del navegador; no incorpora un controlador directo para impresoras térmicas. |
| **Dependencias visuales** | Parte del frontend requiere CDN; la experiencia completa no está preparada para funcionar sin conexión. |

### Acceso y operación

La implementación incluye autorización por roles, protección antifalsificación en formularios, bloqueo temporal tras cinco intentos fallidos y limitación de solicitudes en el inicio de sesión. El registro de auditoría recoge acciones implementadas por los servicios y controladores.

Para una instalación fuera del entorno local, configura las credenciales iniciales, HTTPS y la conexión a SQL Server para ese entorno. Respalda tanto la base de datos como `wwwroot/uploads/`: los archivos cargados no forman parte del repositorio. Los registros de fechas usan la hora local del servidor, por lo que su zona horaria debe corresponder a la operación del gimnasio.

## Contribuir

Puedes [reportar un problema](https://github.com/Lobbyfun/Fitness/issues) o proponer una mejora mediante un pull request. Describe el comportamiento esperado, los pasos para reproducirlo y la validación realizada; para cambios de interfaz, incluye capturas con datos ficticios.

Antes de enviar cambios de código, comprueba que la solución compile con `dotnet build KallpaGymOS.slnx`. Actualmente no se incluye un proyecto de pruebas automatizadas.

## Licencia

Distribuido bajo la [licencia MIT](LICENSE). Copyright © 2026 Luis Felipe CP.

---

<p align="center"><strong>KallpaGymOS</strong><br />Socios, accesos y caja. Una operación conectada.</p>
