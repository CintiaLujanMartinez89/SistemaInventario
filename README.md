# SistemaInventario

Aplicación de escritorio para administrar el inventario de un pequeño comercio. Está desarrollada en C# con Windows Forms y utiliza SQLite para guardar la información.

## Funcionalidades

- Alta, consulta, edición y eliminación de productos, categorías y proveedores.
- Registro de movimientos de entrada y salida que actualizan el stock.
- Búsqueda en las tablas de los formularios.
- Informes de productos con stock en cero, stock negativo, stock alto y menor cantidad de movimientos en un período.
- Inicio de sesión con dos roles: Administrador y Consulta.
- El administrador puede crear usuarios de consulta; estos pueden ver la información, pero no modificarla desde la aplicación.

## Tecnologías

- C# y Windows Forms sobre .NET Framework 4.7.2.
- SQLite mediante Microsoft.Data.Sqlite 6.0.36.
- Visual Studio y NuGet.

## Requisitos

- Windows.
- Visual Studio con la carga de trabajo **Desarrollo de escritorio de .NET**.
- .NET Framework 4.7.2 Developer Pack o una versión compatible instalada.

## Cómo ejecutar el proyecto

1. Clona este repositorio o descarga sus archivos.
2. Abre `SistemaInventario.slnx` en Visual Studio.
3. Espera a que Visual Studio restaure los paquetes NuGet. Si no lo hace automáticamente, usa **Compilar > Restaurar paquetes NuGet**.
4. Comprueba que `SistemaInventario.bd.db` esté presente en la raíz del proyecto. El proyecto la copia a la carpeta de salida durante la compilación.
5. Ejecuta el proyecto con **F5** o **Depurar > Iniciar depuración**.

La aplicación busca el archivo `SistemaInventario.bd.db` junto al ejecutable. Si se mueve el ejecutable fuera de Visual Studio, hay que copiar la base de datos a esa misma carpeta. La cadena de conexión se configura en `App.config`.

## Primer inicio y usuarios

Al iniciar por primera vez, la aplicación solicita crear el usuario Administrador. Elegí un nombre de usuario de al menos 3 caracteres y una contraseña de al menos 8 caracteres; no hay credenciales predeterminadas. Luego podrás iniciar sesión y crear usuarios de rol Consulta desde la sección **Usuarios**.

Las contraseñas se guardan como hashes con sal, no como texto legible. Los permisos de Consulta se aplican dentro de la aplicación; no protegen el archivo SQLite si alguien puede abrirlo directamente con otra herramienta. Conservá una copia de seguridad de `SistemaInventario.bd.db` antes de reemplazarlo o modificarlo.

## Estructura del proyecto

El proyecto mantiene una estructura sencilla dentro de una sola aplicación:

- `Entidades`: clases que representan los datos, como Producto, Categoría, Proveedor y MovimientoStock.
- `Dao`: acceso a SQLite y operaciones de datos.
- `Formularios`: ventanas de la aplicación y sus pantallas.
- `Utilidades`: conexión a la base, sesión y funciones auxiliares.
- `Program.cs`: punto de entrada de la aplicación.
- `App.config`: configuración de la conexión SQLite.

## Estado

Proyecto personal en desarrollo. Las funciones principales de gestión, movimientos, informes y roles de usuario están implementadas; se continúa probando y mejorando la aplicación.
